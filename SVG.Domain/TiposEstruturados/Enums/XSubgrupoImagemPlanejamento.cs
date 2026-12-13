using System.ComponentModel;

namespace SVG.Domain.TiposEstruturados.Enums;

// Identificadores persistidos no banco; a ordem visual é definida separadamente.
public enum XSubgrupoImagemPlanejamento
{
    [Description("DOE - Alvo")] DOEAlvo = 1,
    [Description("PRPO")] PRPO = 2,
    [Description("DROP-OFF")] DropOff = 3,
    [Description("Imagens do Alvo")] ImagensAlvo = 4
}

public static class XOrdemImagensPlanejamento
{
    public static IReadOnlyList<XSubgrupoImagemPlanejamento> Exibicao { get; } = Array.AsReadOnly(new[]
    {
        XSubgrupoImagemPlanejamento.ImagensAlvo,
        XSubgrupoImagemPlanejamento.DOEAlvo,
        XSubgrupoImagemPlanejamento.PRPO,
        XSubgrupoImagemPlanejamento.DropOff
    });
}
