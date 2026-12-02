using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using SVG.Domain.TiposEstruturados.Planejamento;

namespace SVG.Infra.Services;

// Integração reutilizável, exclusivamente no servidor. A chave nunca é enviada ao navegador.
public sealed class GooglePlacesService(HttpClient client, string? apiKey)
{
    public sealed record Consulta(string? PlaceId, string? Texto);

    public static Consulta? ObterConsulta(Uri uri)
    {
        var parametros = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2)).Where(p => p.Length == 2)
            .GroupBy(p => p[0]).ToDictionary(g => g.Key, g => Uri.UnescapeDataString(g.First()[1].Replace('+', ' ')));
        if (parametros.TryGetValue("query_place_id", out var id) && !string.IsNullOrWhiteSpace(id))
            return new(id, null);
        var lugar = Regex.Match(uri.AbsolutePath, @"/maps/place/([^/]+)");
        if (lugar.Success)
            return new(null, Uri.UnescapeDataString(lugar.Groups[1].Value.Replace('+', ' ')));
        foreach (var nome in new[] { "q", "query" })
            if (parametros.TryGetValue(nome, out var texto) && !string.IsNullOrWhiteSpace(texto))
                return texto.StartsWith("place_id:", StringComparison.Ordinal)
                    ? new(texto[9..], null) : new(null, texto);
        return null;
    }

    public async Task<XCoordenadasMaps> ResolverAsync(Consulta consulta, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ValidationException("Este link exige a Places API. Configure GoogleMaps:ApiKey no servidor ou informe as coordenadas manualmente.");
        var detalhes = consulta.PlaceId != null;
        using var request = new HttpRequestMessage(detalhes ? HttpMethod.Get : HttpMethod.Post,
            detalhes ? "https://places.googleapis.com/v1/places/" + Uri.EscapeDataString(consulta.PlaceId!)
                : "https://places.googleapis.com/v1/places:searchText");
        request.Headers.Add("X-Goog-Api-Key", apiKey);
        request.Headers.Add("X-Goog-FieldMask", detalhes ? "id,location,displayName,formattedAddress" : "places.id,places.location,places.displayName,places.formattedAddress,nextPageToken");
        if (!detalhes)
        {
            var body = new Dictionary<string, object?> { ["textQuery"] = consulta.Texto, ["languageCode"] = "pt-BR", ["regionCode"] = "BR", ["pageSize"] = 2 };
            request.Content = JsonContent.Create(body);
        }
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new ValidationException(response.StatusCode switch
            {
                HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized => "A Places API recusou a consulta. Verifique a chave do servidor, as restrições, o faturamento e a ativação da Places API (New).",
                HttpStatusCode.TooManyRequests => "A cota de consultas da Places API foi atingida. Tente novamente mais tarde ou preencha as coordenadas manualmente.",
                _ => "Não foi possível consultar o local na Places API. Use um link com o ponto marcado ou preencha as coordenadas manualmente."
            });
        try
        {
            using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            var local = json.RootElement;
            if (!detalhes)
            {
                if (!local.TryGetProperty("places", out var locais) || locais.GetArrayLength() == 0)
                    throw new ValidationException("A Places API não encontrou esse local. Preencha as coordenadas manualmente.");
                if (locais.GetArrayLength() != 1 || local.TryGetProperty("nextPageToken", out _))
                    throw new ValidationException("A Places API encontrou mais de um local. Compartilhe o link do ponto exato ou informe as coordenadas manualmente.");
                local = locais[0];
            }
            var location = local.GetProperty("location");
            var lat = location.GetProperty("latitude").GetDecimal();
            var lon = location.GetProperty("longitude").GetDecimal();
            if (lat is < -90 or > 90 || lon is < -180 or > 180) throw new JsonException();
            var id = local.GetProperty("id").GetString();
            var nome = local.GetProperty("displayName").GetProperty("text").GetString();
            var endereco = local.GetProperty("formattedAddress").GetString();
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(endereco))
                throw new JsonException();
            return new(decimal.Round(lat, 7), decimal.Round(lon, 7), id, nome, endereco, !detalhes);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new ValidationException("A Places API retornou uma localização inválida. Preencha as coordenadas manualmente.");
        }
    }

}
