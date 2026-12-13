namespace SVG.Domain.TiposEstruturados.Planejamento;

public record XArquivoRascunho(string Campo, string Nome, string Tipo, byte[] Conteudo);
public record XRascunhoPlanejamento(string Revisao, DateTimeOffset AtualizadoEm,
    Dictionary<string, string[]> Campos, List<XArquivoRascunho> Arquivos)
{
    public bool TemConteudo()
    {
        if (Arquivos.Count > 0) return true;
        static bool Preenchido(string nome, string? valor) =>
            !nome.StartsWith("__") && nome is not ("ID" or "Versao" or "ExibirPlanejamentoCompleto" or "Situacao")
            && !string.IsNullOrWhiteSpace(valor) && valor is not ("false" or "False");
        if (Campos.Any(c => c.Value.Any(v => Preenchido(c.Key,v)))) return true;
        if (!Campos.TryGetValue("__interface",out var estados)) return false;
        try
        {
            using var json=System.Text.Json.JsonDocument.Parse(estados.FirstOrDefault() ?? "{}");
            if (!json.RootElement.TryGetProperty("controles",out var controles)) return false;
            return controles.EnumerateArray().Any(c =>
            {
                var tipo=c.TryGetProperty("tipo",out var t)?t.GetString():null;
                if(tipo is "checkbox" or "radio") return c.TryGetProperty("marcado",out var m) && m.ValueKind==System.Text.Json.JsonValueKind.True;
                var nome=c.TryGetProperty("nome",out var n)?n.GetString():null;
                if(string.IsNullOrEmpty(nome))nome=c.TryGetProperty("id",out var id)?id.GetString():null;
                return Preenchido(nome ?? "",c.TryGetProperty("valor",out var v)?v.GetString():null);
            });
        }
        catch(System.Text.Json.JsonException) { return false; }
    }
}
