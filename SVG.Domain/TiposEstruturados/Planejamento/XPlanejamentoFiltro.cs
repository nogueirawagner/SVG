namespace SVG.Domain.TiposEstruturados.Planejamento;

public record XPlanejamentoFiltro(string? Responsavel = null, string? Situacao = null,
    DateTime? DataInicial = null, DateTime? DataFinal = null);
