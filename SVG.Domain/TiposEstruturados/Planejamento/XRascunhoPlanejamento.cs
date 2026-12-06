namespace SVG.Domain.TiposEstruturados.Planejamento;

public record XArquivoRascunho(string Campo, string Nome, string Tipo, byte[] Conteudo);
public record XRascunhoPlanejamento(string Revisao, DateTimeOffset AtualizadoEm,
    Dictionary<string, string[]> Campos, List<XArquivoRascunho> Arquivos);
