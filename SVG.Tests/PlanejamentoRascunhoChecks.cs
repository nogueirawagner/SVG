using SVG.Domain.TiposEstruturados.Planejamento;
using SVG.Domain.Interfaces.Services;
using SVG.Infra.Storage;

public static class PlanejamentoRascunhoChecks
{
    public static void Run()
    {
        var raiz=Path.Combine(Path.GetTempPath(),"svg-rascunho-test-"+Guid.NewGuid().ToString("N"));
        try
        {
            var store=new ArmazenamentoRascunhoPlanejamentoLocal(raiz);
            void Check(bool ok){if(!ok)throw new Exception("Falha na recuperação de rascunhos.");}
            var campos=new Dictionary<string,string[]>{{"Nome",new[]{"Incompleto"}},{"Latitude",new[]{""}}};
            var arquivos=new List<XArquivoRascunho>{new("Foto_0","foto.png","image/png",new byte[]{1,2,3})};
            var primeiro=store.Salvar("operador-a",0,null,campos,arquivos);
            Check(store.Obter("operador-b",0)==null);
            Check(store.Obter("operador-a",1)==null);
            var recuperado=store.Obter("operador-a",0)!;
            Check(recuperado.Campos["Latitude"][0]=="" && recuperado.Arquivos.Single().Conteudo.SequenceEqual(new byte[]{1,2,3}));
            campos=new(){{"Nome",new[]{"Alterado"}}};
            var segundo=store.Salvar("operador-a",0,primeiro.Revisao,campos,new());
            try{store.Salvar("operador-a",0,primeiro.Revisao,new(){{"Nome",new[]{"Obsoleto"}}},new());throw new Exception("Sobrescrita concorrente aceita.");}
            catch(InvalidOperationException){}
            store.Excluir("operador-a",0,primeiro.Revisao);
            Check(store.Obter("operador-a",0)!.Revisao==segundo.Revisao);
            store.Excluir("operador-a",0,segundo.Revisao);
            Check(store.Obter("operador-a",0)==null);
            Console.WriteLine("Rascunhos: recuperação de campos incompletos e arquivos, isolamento e concorrência verificados.");
        }
        finally { if(Directory.Exists(raiz))Directory.Delete(raiz,true); }
    }
}
