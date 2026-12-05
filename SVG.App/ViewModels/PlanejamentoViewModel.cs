using SVG.Domain.TiposEstruturados.Planejamento;
namespace SVG.App.ViewModels;
public class PlanejamentoViewModel : XPlanejamentoEntrada
{
    public string? GoogleMapsPlaceIdConfirmado { get; set; }
    public bool ExibirPlanejamentoCompleto { get; set; }
}
