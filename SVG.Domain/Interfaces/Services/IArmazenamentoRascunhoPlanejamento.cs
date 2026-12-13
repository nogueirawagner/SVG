using SVG.Domain.TiposEstruturados.Planejamento;
namespace SVG.Domain.Interfaces.Services;

// Cópia de recuperação: aceita um formulário incompleto sem criar entidades parciais.
public interface IArmazenamentoRascunhoPlanejamento
{
    bool Existe(string usuario, int planejamentoId);
    XRascunhoPlanejamento? Obter(string usuario, int planejamentoId);
    XRascunhoPlanejamento Salvar(string usuario, int planejamentoId, string? revisao,
        Dictionary<string, string[]> campos, List<XArquivoRascunho> arquivos);
    void Excluir(string usuario, int planejamentoId, string revisao);
    void ExcluirPlanejamento(int planejamentoId);
}
