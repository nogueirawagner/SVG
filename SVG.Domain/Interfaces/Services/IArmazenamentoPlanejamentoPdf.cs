namespace SVG.Domain.Interfaces.Services;

public interface IArmazenamentoPlanejamentoPdf
{
    byte[] ObterOuGerar(int planejamentoId, string secao, string nomeArquivo, Func<byte[]> gerar);
    void Excluir(int planejamentoId);
}
