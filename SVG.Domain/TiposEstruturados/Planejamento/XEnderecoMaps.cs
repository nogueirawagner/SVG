namespace SVG.Domain.TiposEstruturados.Planejamento;

public record XSugestaoEnderecoMaps(string PlaceId, string Descricao);
public record XEnderecoMaps(string PlaceId, string Endereco, decimal Latitude, decimal Longitude,
    string? Logradouro, string? Cidade, string? UF, string? Bairro = null);
