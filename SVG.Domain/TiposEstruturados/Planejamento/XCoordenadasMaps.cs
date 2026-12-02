namespace SVG.Domain.TiposEstruturados.Planejamento;

public record XCoordenadasMaps(decimal Latitude, decimal Longitude, string? PlaceId = null, string? Nome = null, string? Endereco = null, bool RequerConfirmacao = false);
