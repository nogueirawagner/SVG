using SVG.Domain.TiposEstruturados.Planejamento;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SVG.Domain.Interfaces.Services;

namespace SVG.Infra.Storage;

public class ArmazenamentoRascunhoPlanejamentoLocal(string raiz) : IArmazenamentoRascunhoPlanejamento
{
    private string Caminho(string usuario, int id)
    {
        if (string.IsNullOrWhiteSpace(usuario) || id < 0) throw new ArgumentException("Rascunho inválido.");
        var pasta=Path.Combine(Path.GetFullPath(raiz), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(usuario))));
        Directory.CreateDirectory(pasta);
        return Path.Combine(pasta, id+".zip");
    }
    private static FileStream Bloquear(string caminho)
    {
        for (int i=0;;i++)
        {
            try { return new FileStream(caminho+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None,4096,FileOptions.DeleteOnClose); }
            catch(IOException) when(i<50) { Thread.Sleep(20); }
        }
    }
    private static XRascunhoPlanejamento? Ler(string caminho)
    {
        if(!File.Exists(caminho))return null;
        using var zip=ZipFile.OpenRead(caminho);
        using var dados=zip.GetEntry("dados.json")!.Open();
        var r=JsonSerializer.Deserialize<XRascunhoPlanejamento>(dados)!;
        for(int i=0;i<r.Arquivos.Count;i++)
        {
            using var entrada=zip.GetEntry("arquivo-"+i)!.Open();
            using var memoria=new MemoryStream(); entrada.CopyTo(memoria);
            r.Arquivos[i]=r.Arquivos[i] with { Conteudo=memoria.ToArray() };
        }
        return r;
    }
    public bool Existe(string usuario,int planejamentoId)=>Obter(usuario,planejamentoId)!=null;
    public XRascunhoPlanejamento? Obter(string usuario,int planejamentoId)
    {
        var caminho=Caminho(usuario,planejamentoId);
        using var bloqueio=Bloquear(caminho);
        var r=Ler(caminho);
        return r?.TemConteudo()==true?r:null;
    }
    public XRascunhoPlanejamento Salvar(string usuario,int planejamentoId,string? revisao,Dictionary<string,string[]> campos,List<XArquivoRascunho> arquivos)
    {
        var caminho=Caminho(usuario,planejamentoId);
        using var bloqueio=Bloquear(caminho);
        var anterior=Ler(caminho);
        if(anterior?.TemConteudo()==false)anterior=null;
        if(anterior!=null && anterior.Campos.Count==campos.Count && anterior.Campos.All(p=>campos.TryGetValue(p.Key,out var v) && p.Value.SequenceEqual(v))
            && anterior.Arquivos.Count==arquivos.Count && anterior.Arquivos.Zip(arquivos).All(p=>p.First.Campo==p.Second.Campo && p.First.Nome==p.Second.Nome && p.First.Tipo==p.Second.Tipo && p.First.Conteudo.SequenceEqual(p.Second.Conteudo)))return anterior;
        if((anterior?.Revisao??"")!=(revisao??""))throw new InvalidOperationException("O rascunho foi alterado em outra aba. Reabra a edição para recuperar a versão atual.");
        var r=new XRascunhoPlanejamento(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,campos,arquivos);
        if(!r.TemConteudo()) { if(File.Exists(caminho))File.Delete(caminho); return r with { Revisao="" }; }
        var temporario=caminho+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var zip=ZipFile.Open(temporario,ZipArchiveMode.Create))
            {
                using(var dados=zip.CreateEntry("dados.json").Open())
                    JsonSerializer.Serialize(dados,r with { Arquivos=arquivos.Select(a=>a with { Conteudo=Array.Empty<byte>() }).ToList() });
                for(int i=0;i<arquivos.Count;i++)
                {
                    using var arquivo=zip.CreateEntry("arquivo-"+i,CompressionLevel.NoCompression).Open();
                    arquivo.Write(arquivos[i].Conteudo);
                }
            }
            File.Move(temporario,caminho,true);
            return r;
        }
        finally { if(File.Exists(temporario))File.Delete(temporario); }
    }
    public void Excluir(string usuario,int planejamentoId,string revisao)
    {
        var caminho=Caminho(usuario,planejamentoId);
        using var bloqueio=Bloquear(caminho);
        if(Ler(caminho)?.Revisao==revisao)File.Delete(caminho);
    }
    public void ExcluirPlanejamento(int planejamentoId)
    {
        if(planejamentoId<=0)throw new ArgumentOutOfRangeException(nameof(planejamentoId));
        if(!Directory.Exists(raiz))return;
        foreach(var pasta in Directory.EnumerateDirectories(raiz))
        {
            if((File.GetAttributes(pasta)&FileAttributes.ReparsePoint)!=0)continue;
            var caminho=Path.Combine(pasta,planejamentoId+".zip");
            using var bloqueio=Bloquear(caminho);
            if(File.Exists(caminho))File.Delete(caminho);
        }
    }
}
