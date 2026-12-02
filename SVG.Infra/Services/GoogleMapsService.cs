using System.ComponentModel.DataAnnotations;
using System.Net;
using SVG.Domain.Interfaces.Services;
using SVG.Domain.TiposEstruturados.Planejamento;

namespace SVG.Infra.Services;

// O HttpClient deve ter AllowAutoRedirect=false: cada destino é validado antes do acesso.
public sealed class GoogleMapsService(HttpClient client, string? serverApiKey = null) : IGoogleMapsService
{
    private const string SemCoordenadas = "Não foi possível identificar o ponto nesse link. No Google Maps, selecione o local e copie o link de compartilhar com o ponto marcado.";

    public async Task<XCoordenadasMaps> ResolverAsync(string link, CancellationToken cancellationToken = default)
    {
        var uri = ValidarUrl(link);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(12));
        try
        {
            for (var salto = 0; salto < 6; salto++)
            {
                if (uri.AbsolutePath.Contains("/dir/", StringComparison.Ordinal))
                    throw new ValidationException("Use o link de um local, não de uma rota.");
                var consulta = GooglePlacesService.ObterConsulta(uri);
                if (consulta != null)
                    return await new GooglePlacesService(client, serverApiKey).ResolverAsync(consulta, timeout.Token);
                // Só expande encurtadores e links Maps. Não lê nem interpreta HTML remoto.
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
                if (response.StatusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Redirect
                    or HttpStatusCode.SeeOther or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect)
                {
                    var location = response.Headers.Location;
                    if (location == null) break;
                    uri = ValidarUrl(new Uri(uri, location).AbsoluteUri);
                    continue;
                }
                break;
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { throw new ValidationException("O Google Maps demorou para responder. Tente novamente ou use o link completo do ponto."); }
        catch (HttpRequestException)
        { throw new ValidationException("Não foi possível consultar o Google Maps. Tente novamente ou use o link completo do ponto."); }
        throw new ValidationException(SemCoordenadas);
    }

    public static Uri ValidarUrl(string link)
    {
        if (string.IsNullOrWhiteSpace(link) || link.Length > 2048 || !Uri.TryCreate(link.Trim(), UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || !uri.IsDefaultPort || uri.UserInfo.Length > 0)
            throw new ValidationException("Informe um link HTTPS válido do Google Maps (até 2048 caracteres).");
        var host = uri.IdnHost.ToLowerInvariant();
        var path = uri.AbsolutePath;
        var mapsPath = path == "/maps" || path.StartsWith("/maps/", StringComparison.Ordinal);
        var permitido = host == "maps.app.goo.gl"
            || host == "goo.gl" && path.StartsWith("/maps/", StringComparison.Ordinal)
            || (host is "google.com" or "www.google.com" or "google.com.br" or "www.google.com.br") && mapsPath
            || (host is "maps.google.com" or "maps.google.com.br") && (mapsPath || path == "/");
        if (!permitido) throw new ValidationException("Use um link de localização do Google Maps.");
        return uri;
    }

}
