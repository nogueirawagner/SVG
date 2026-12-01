using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using SVG.Domain.Entities;

namespace SVG.WebApp.Configurations;

public enum FinalidadeVerificacao { Cadastro, AlterarSenha }

// Estado privado do servidor. Registrar como singleton para serializar consumo e limites.
// Para múltiplas instâncias, substituir por armazenamento compartilhado com operações atômicas.
// Reiniciar o processo invalida os desafios e reinicia os limites.
public sealed class VerificacaoCadastro
{
    private readonly IMemoryCache cache;
    private readonly TimeProvider clock;
    private readonly object sync = new();
    private sealed record Desafio(string Login, FinalidadeVerificacao Finalidade, string[] Perguntas, bool[] Respostas, DateTimeOffset Expira, bool Aprovado = false);
    private sealed record Limite(int Quantidade, DateTimeOffset Expira);

    public VerificacaoCadastro(IMemoryCache cache, TimeProvider clock)
    {
        this.cache = cache;
        this.clock = clock;
    }

    public bool PermitirInicio(string login, string ip)
    {
        lock (sync)
        {
            var now = clock.GetUtcNow();
            var matricula = cache.Get<Limite>("cadastro:login:" + login);
            var origem = cache.Get<Limite>("cadastro:ip:" + ip);
            if (matricula?.Expira > now || (origem?.Expira > now && origem.Quantidade >= 5)) return false;
            cache.Set("cadastro:login:" + login, new Limite(1, now.AddMinutes(15)), TimeSpan.FromMinutes(15));
            var limite = origem?.Expira > now
                ? origem with { Quantidade = origem.Quantidade + 1 }
                : new Limite(1, now.AddMinutes(15));
            cache.Set("cadastro:ip:" + ip, limite, TimeSpan.FromMinutes(15));
            return true;
        }
    }

    public (string Token, string[] Perguntas)? Iniciar(string login, Operador? candidato,
        IEnumerable<Operador> operadores, IEnumerable<Sessao> secoes, FinalidadeVerificacao finalidade = FinalidadeVerificacao.Cadastro)
    {
        var sections = secoes.Where(s => !string.IsNullOrWhiteSpace(s.Nome)).ToDictionary(s => s.ID);
        var conhecidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SOR", "SOT", "SAAEI", "GAB", "SI" };
        var elegiveis = operadores.Where(o => o.ID != candidato?.ID && !string.IsNullOrWhiteSpace(o.Nome)
            && sections.TryGetValue(o.SessaoID, out var secao)
            && (o.SessaoID == candidato?.SessaoID || conhecidas.Contains(secao.Nome.Trim())))
            .DistinctBy(o => o.ID).ToList();
        // Não reduzir silenciosamente a barreira quando faltarem dados.
        if (elegiveis.Count < 4 || sections.Count < 2) return null;
        var perguntas = new List<string>();
        var respostas = new List<bool>();
        for (var i = 0; i < 4; i++)
        {
            var index = RandomNumberGenerator.GetInt32(elegiveis.Count);
            var operador = elegiveis[index];
            elegiveis.RemoveAt(index);
            var resposta = RandomNumberGenerator.GetInt32(2) == 1;
            var alternativas = sections.Values.Where(s => s.ID != operador.SessaoID).ToArray();
            var secao = resposta ? sections[operador.SessaoID] : alternativas[RandomNumberGenerator.GetInt32(alternativas.Length)];
            var nomeExibicao = string.IsNullOrWhiteSpace(operador.Alcunha)
                ? operador.Nome.Trim()
                : operador.Alcunha.Trim();
            perguntas.Add($"O operador {nomeExibicao} pertence à seção {secao.Nome}?");
            respostas.Add(resposta);
        }
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        cache.Set("cadastro:desafio:" + token,
            new Desafio(login, finalidade, perguntas.ToArray(), respostas.ToArray(), clock.GetUtcNow().AddMinutes(10)), TimeSpan.FromMinutes(10));
        return (token, perguntas.ToArray());
    }

    public bool Responder(string? token, string login, string[]? respostas, FinalidadeVerificacao finalidade = FinalidadeVerificacao.Cadastro)
    {
        lock (sync)
        {
            var desafio = Obter(token, login, finalidade);
            if (desafio == null || desafio.Aprovado) return false;
            cache.Remove("cadastro:desafio:" + token);
            if (respostas == null || respostas.Length != 4 || respostas.Where((r, i) =>
                r != (desafio.Respostas[i] ? "sim" : "nao")).Any()) return false;
            cache.Set("cadastro:desafio:" + token, desafio with { Aprovado = true }, TimeSpan.FromMinutes(10));
            return true;
        }
    }

    public bool Aprovado(string? token, string login, FinalidadeVerificacao finalidade = FinalidadeVerificacao.Cadastro)
    {
        lock (sync) return Obter(token, login, finalidade)?.Aprovado == true;
    }

    public bool Consumir(string? token, string login, FinalidadeVerificacao finalidade = FinalidadeVerificacao.Cadastro)
    {
        lock (sync)
        {
            if (Obter(token, login, finalidade)?.Aprovado != true) return false;
            cache.Remove("cadastro:desafio:" + token);
            return true;
        }
    }

    private Desafio? Obter(string? token, string login, FinalidadeVerificacao finalidade)
    {
        if (string.IsNullOrEmpty(token) || token.Length != 64) return null;
        var desafio = cache.Get<Desafio>("cadastro:desafio:" + token);
        return desafio?.Login == login && desafio.Finalidade == finalidade && desafio.Expira > clock.GetUtcNow() ? desafio : null;
    }
}
