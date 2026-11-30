using SVG.App.Interfaces;
using SVG.Domain.Interfaces.Services;
using SVG.Domain.Entities;
using SVG.Domain.TiposEstruturados.Planejamento;
using System.ComponentModel.DataAnnotations;
namespace SVG.App.Services;

public class PlanejamentoDocumentoAppService(IPlanejamentoService planejamentos, IGeradorPlanejamentoPdf gerador,
    IArmazenamentoPlanejamentoPdf armazenamentoPdf) : IPlanejamentoDocumentoAppService
{
    public XDocumentoPlanejamento? GerarPdf(int id, string urlBase)
    {
        var planejamento=planejamentos.Obter(id);
        if(planejamento==null) return null;
        if(planejamento.Situacao!="Finalizado")
            throw new ValidationException("O PDF está disponível apenas para planejamentos finalizados.");
        // Mesma origem do título do Index, removendo somente caracteres inválidos em nomes de arquivo.
        var titulo=planejamento.ObterTituloExibicao();
        var nomeArquivo=new string(titulo.Select(c=>char.IsControl(c) || "<>:\"/\\|?*".Contains(c)?'-':c).ToArray()).TrimEnd(' ','.')+".pdf";
        var conteudo=armazenamentoPdf.ObterOuGerar(id,planejamento.Secao.Nome,nomeArquivo,()=>
        {
            var fotos=new Dictionary<int,AnexoAlvo>();
            foreach(var alvoId in planejamento.Alvos.Select(a=>a.AlvoID).Distinct())
            {
                var foto=planejamentos.ObterFoto(alvoId);
                if(foto!=null) fotos[alvoId]=foto;
            }
            return gerador.Gerar(planejamento,fotos,urlBase);
        });
        return new XDocumentoPlanejamento(conteudo,nomeArquivo);
    }
}
