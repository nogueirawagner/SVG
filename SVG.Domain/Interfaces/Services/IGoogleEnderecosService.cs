using SVG.Domain.TiposEstruturados.Planejamento;
namespace SVG.Domain.Interfaces.Services;

public interface IGoogleEnderecosService
{
    Task<IReadOnlyList<XSugestaoEnderecoMaps>> SugerirAsync(string texto, string sessao, CancellationToken cancellationToken);
    Task<XEnderecoMaps> ObterAsync(string placeId, string sessao, CancellationToken cancellationToken);
}
