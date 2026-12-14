using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;
using SVG.Domain.Interfaces.Services;
using SVG.Domain.TiposEstruturados.Planejamento;

namespace SVG.Infra.Services;

// Autocomplete e Details usam a mesma chave e o mesmo token de sessão.
public sealed class GoogleEnderecosService(HttpClient client, string? apiKey) : IGoogleEnderecosService
{
    private HttpRequestMessage Pedido(HttpMethod method,string path,string campos)
    {
        if(string.IsNullOrWhiteSpace(apiKey))throw new ValidationException("Configure GoogleMaps:ApiKey para pesquisar endereços.");
        var request=new HttpRequestMessage(method,"https://places.googleapis.com/v1/"+path);
        request.Headers.Add("X-Goog-Api-Key",apiKey);
        request.Headers.Add("X-Goog-FieldMask",campos);
        return request;
    }
    private static void ValidarSessao(string sessao)
    {
        if(!Guid.TryParseExact(sessao,"D",out _))throw new ValidationException("Sessão de pesquisa inválida. Digite o endereço novamente.");
    }
    private async Task<JsonDocument> Enviar(HttpRequestMessage request,CancellationToken ct)
    {
        using var response=await client.SendAsync(request,ct);
        if(!response.IsSuccessStatusCode)throw new ValidationException("Não foi possível consultar endereços no Google Maps. Verifique a disponibilidade e a configuração da Places API (New).");
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct),cancellationToken:ct);
    }
    public async Task<IReadOnlyList<XSugestaoEnderecoMaps>> SugerirAsync(string texto,string sessao,CancellationToken cancellationToken)
    {
        ValidarSessao(sessao);
        texto=(texto??"").Trim();
        if(texto.Length<3)return Array.Empty<XSugestaoEnderecoMaps>();
        if(texto.Length>200)throw new ValidationException("Digite até 200 caracteres para buscar o endereço.");
        using var request=Pedido(HttpMethod.Post,"places:autocomplete","suggestions.placePrediction.placeId,suggestions.placePrediction.text.text");
        request.Content=JsonContent.Create(new {input=texto,sessionToken=sessao,languageCode="pt-BR",regionCode="BR",includedRegionCodes=new[]{"br"},
            locationBias=new {circle=new {center=new {latitude=-15.78,longitude=-47.93},radius=50000}}});
        using var json=await Enviar(request,cancellationToken);
        if(!json.RootElement.TryGetProperty("suggestions",out var suggestions))return Array.Empty<XSugestaoEnderecoMaps>();
        return suggestions.EnumerateArray().Where(s=>s.TryGetProperty("placePrediction",out _)).Take(5).Select(s=>
        {
            var p=s.GetProperty("placePrediction");
            return new XSugestaoEnderecoMaps(p.GetProperty("placeId").GetString()!,p.GetProperty("text").GetProperty("text").GetString()!);
        }).ToList();
    }
    public async Task<XEnderecoMaps> ObterAsync(string placeId,string sessao,CancellationToken cancellationToken)
    {
        ValidarSessao(sessao);
        if(string.IsNullOrWhiteSpace(placeId)||placeId.Length>300)throw new ValidationException("Selecione um endereço da lista.");
        using var request=Pedido(HttpMethod.Get,"places/"+Uri.EscapeDataString(placeId)+"?languageCode=pt-BR&regionCode=BR&sessionToken="+Uri.EscapeDataString(sessao),"id,formattedAddress,location,addressComponents");
        using var json=await Enviar(request,cancellationToken);
        var p=json.RootElement;var location=p.GetProperty("location");
        var lat=location.GetProperty("latitude").GetDecimal();var lon=location.GetProperty("longitude").GetDecimal();
        if(lat is < -90 or > 90 || lon is < -180 or > 180)throw new ValidationException("O Google Maps retornou coordenadas inválidas.");
        string? Componente(string type,bool shortName=false) => p.TryGetProperty("addressComponents",out var components)
            ? components.EnumerateArray().Where(c=>c.GetProperty("types").EnumerateArray().Any(t=>t.GetString()==type))
                .Select(c=>c.GetProperty(shortName?"shortText":"longText").GetString()).FirstOrDefault() : null;
        return new(p.GetProperty("id").GetString()!,p.GetProperty("formattedAddress").GetString()!,lat,lon,
            Componente("route"),Componente("locality")??Componente("administrative_area_level_2"),Componente("administrative_area_level_1",true),
            Componente("sublocality_level_1")??Componente("neighborhood"));
    }
}
