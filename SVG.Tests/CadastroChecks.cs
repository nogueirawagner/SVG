using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SVG.App.Interface;
using SVG.App.Interfaces;
using SVG.Domain.Configurations.Interface;
using SVG.Domain.Entities;
using SVG.Domain.Entities.Identity;
using SVG.WebApp.Configurations;
using SVG.WebApp.Controllers;

public static class CadastroChecks
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    public static async Task Run()
    {
        var count = 0;
        void Check(bool ok, string message) { if (!ok) throw new Exception(message); count++; }
        var sections = new[] { "SOE I", "SOE II", "SOE III", "SOE IV", "SOR", "SOT", "SAAEI", "GAB", "SI" }
            .Select((name, i) => new Sessao { ID = i + 1, Nome = name }).ToArray();
        var operators = Enumerable.Range(1, 27).Select(i => new Operador {
            ID = i, Nome = $"Pessoa {i:D2}", Matricula = (1000 + i).ToString(),
            SessaoID = (i - 1) % 9 + 1, Alcunha = $"Nome {i}", NumericaDOE = i }).ToArray();
        string[] Answers(IEnumerable<string> questions) => questions.Select(q => {
            var op = operators.Single(o => q.Contains(o.Alcunha + " pertence"));
            return q.EndsWith($"seção {sections.Single(s => s.ID == op.SessaoID).Nome}?") ? "sim" : "nao";
        }).ToArray();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var clock = new Clock();
        var verification = new VerificacaoCadastro(cache, clock);
        var nomes = new[] {
            new Operador { ID = 101, Nome = "Nome completo oculto", Alcunha = "  Falcão  ", SessaoID = 5 },
            new Operador { ID = 102, Nome = "Nome sem alcunha", Alcunha = null!, SessaoID = 5 },
            new Operador { ID = 103, Nome = "Nome com alcunha vazia", Alcunha = "", SessaoID = 5 },
            new Operador { ID = 104, Nome = "Nome com espaços", Alcunha = "   ", SessaoID = 5 }
        };
        var perguntasNomes = verification.Iniciar("nomes", null, nomes, sections)!.Value.Perguntas;
        Check(perguntasNomes.Any(q => q.StartsWith("O operador Falcão pertence")) &&
            perguntasNomes.All(q => !q.Contains("Nome completo oculto")), "Nome completo exposto apesar do nome de guerra.");
        foreach (var nome in nomes.Skip(1))
            Check(perguntasNomes.Any(q => q.StartsWith($"O operador {nome.Nome} pertence")), "Nome completo não utilizado na ausência de nome de guerra.");

        for (var i = 0; i < 40; i++)
        {
            var challenge = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
            Check(challenge.Perguntas.Length == 4 && challenge.Perguntas.Distinct().Count() == 4, "Perguntas duplicadas ou quantidade inválida.");
            foreach (var q in challenge.Perguntas)
            {
                var op = operators.Single(o => q.Contains(o.Alcunha + " pertence"));
                Check(op.ID != 1 && (op.SessaoID == 1 || op.SessaoID >= 5), "SOE de outra seção ou candidato incluído.");
            }
        }
        var good = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
        Check(!verification.Aprovado(good.Token, "1001"), "Desafio liberado sem respostas.");
        Check(!verification.Responder(good.Token, "1002", Answers(good.Perguntas)), "Troca de matrícula aceita.");
        Check(verification.Responder(good.Token, "1001", Answers(good.Perguntas)), "Respostas corretas rejeitadas.");
        Check(!verification.Consumir(good.Token, "1002"), "Aprovação transferível.");
        Check(verification.Consumir(good.Token, "1001") && !verification.Consumir(good.Token, "1001"), "Aprovação reutilizável.");
        var wrong = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
        var answers = Answers(wrong.Perguntas);
        answers[0] = answers[0] == "sim" ? "nao" : "sim";
        Check(!verification.Responder(wrong.Token, "1001", answers), "Um erro foi aceito.");
        Check(!verification.Responder(wrong.Token, "1001", Answers(wrong.Perguntas)), "Tentativa errada reutilizável.");
        foreach (var invalid in new[] { Array.Empty<string>(), new[] { "sim" }, new[] { "true", "true", "true", "true" }, new[] { "sim", "sim", "sim", "sim", "sim" } })
        {
            var challenge = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
            Check(!verification.Responder(challenge.Token, "1001", invalid), "Respostas inválidas aceitas.");
        }
        var expired = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
        verification.Responder(expired.Token, "1001", Answers(expired.Perguntas));
        clock.Now = clock.Now.AddMinutes(11);
        Check(!verification.Consumir(expired.Token, "1001"), "Aprovação expirada aceita.");
        Check(verification.Iniciar("1001", operators[0], operators.Take(2), sections) == null, "Base insuficiente liberou cadastro.");
        Check(verification.PermitirInicio("1001", "ip") && !verification.PermitirInicio("1001", "outro-ip"), "Limite por matrícula falhou.");
        for (var i = 2; i <= 5; i++) Check(verification.PermitirInicio("limite" + i, "ip"), "Limite prematuro.");
        Check(!verification.PermitirInicio("limite6", "ip"), "Limite por origem falhou.");
        clock.Now = clock.Now.AddMinutes(16);
        Check(verification.PermitirInicio("1001", "ip"), "Limite não expirou.");

        T Proxy<T>(Func<string, object?[]?, object?> handler) where T : class
        {
            var proxy = DispatchProxy.Create<T, RepositoryProxy>();
            ((RepositoryProxy)(object)proxy).Handler = handler;
            return proxy;
        }
        var writes = 0;
        var users = Proxy<IUsuarioAppService>((method, args) => method switch {
            "ObterPorLoginAsync" => Task.FromResult<Usuario?>(null),
            "CriarUsuarioComSenhaAsync" => Save(),
            _ => throw new Exception("Chamada inesperada: " + method)
        });
        Task Save() { writes++; return Task.CompletedTask; }
        var ops = Proxy<IOperadorAppService>((method, args) => method == "GetAll" ? operators : null);
        var secs = Proxy<ISessaoAppService>((method, args) => sections);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions {
            ApplicationName = typeof(AuthController).Assembly.FullName,
            ContentRootPath = Path.GetFullPath("SVG.WebApp"), EnvironmentName = "Development" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Services.AddControllersWithViews().AddApplicationPart(typeof(AuthController).Assembly);
        builder.Services.AddSingleton(users); builder.Services.AddSingleton(ops); builder.Services.AddSingleton(secs);
        builder.Services.AddSingleton(Proxy<IClaimsFactory>((m, a) => null));
        builder.Services.AddSingleton(Proxy<IUserContext>((m, a) => m == "get_IsAuthenticated" ? false : null));
        using var webCache = new MemoryCache(new MemoryCacheOptions());
        builder.Services.AddSingleton(new VerificacaoCadastro(webCache, TimeProvider.System));
        await using var app = builder.Build();
        app.MapControllerRoute("default", "{controller=Auth}/{action=Login}/{id?}");
        await app.StartAsync();
        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var handler = new HttpClientHandler { AllowAutoRedirect = false, CookieContainer = new CookieContainer() };
        using var client = new HttpClient(handler) { BaseAddress = new Uri(address) };
        var html = await client.GetStringAsync("/Auth/CriarUsuario");
        string Csrf(string page) => WebUtility.HtmlDecode(Regex.Match(page, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value);
        async Task<HttpResponseMessage> Post(string action, string page, params (string, string)[] fields)
        {
            var form = fields.Select(f => new KeyValuePair<string, string>(f.Item1, f.Item2)).ToList();
            form.Add(new("__RequestVerificationToken", Csrf(page)));
            return await client.PostAsync("/Auth/" + action, new FormUrlEncodedContent(form));
        }
        Check(!html.Contains("name=\"senha\"") && !html.Contains("Pessoa"), "Tela inicial expõe senha ou operadores.");
        var loginHtml = await client.GetStringAsync("/Auth/Login");
        Check(!loginHtml.Contains("Pessoa") && !loginHtml.Contains("SessaoID"), "Login expõe base de operadores.");
        var noCsrf = await client.PostAsync("/Auth/IniciarCadastro", new FormUrlEncodedContent(new Dictionary<string, string> { ["login"] = "1002" }));
        Check(noCsrf.StatusCode == HttpStatusCode.BadRequest, "Antiforgery ausente.");
        var bypass = await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"));
        Check(writes == 0 && !(await bypass.Content.ReadAsStringAsync()).Contains("name=\"senha\""), "POST direto liberou cadastro.");
        var start = await Post("IniciarCadastro", html, ("login", "1.001"));
        html = await start.Content.ReadAsStringAsync();
        Check(start.IsSuccessStatusCode && !html.Contains("name=\"senha\""), "Perguntas não renderizaram ou expuseram senha.");
        var questions = Regex.Matches(html, "<legend[^>]*>\\d+\\. (.*?)</legend>").Select(m => WebUtility.HtmlDecode(m.Groups[1].Value)).ToArray();
        Check(questions.Length == 4, "Quatro perguntas não renderizadas.");
        var fields = Answers(questions).Select((a, i) => ($"respostas[{i}]", a)).Append(("login", "1001")).ToArray();
        var verified = await Post("VerificarCadastro", html, fields);
        html = await verified.Content.ReadAsStringAsync();
        Check(verified.IsSuccessStatusCode && html.Contains("name=\"senha\""), "Senha não liberada após acerto.");
        var created = await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"), ("alcunha", "Nome 1"), ("numericaDOE", "1"));
        Check(created.StatusCode == HttpStatusCode.Redirect && writes == 1, "Cadastro aprovado falhou.");
        await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"));
        Check(writes == 1, "Replay criou outro usuário.");
        await app.StopAsync();
        Console.WriteLine($"Cadastro: {count} verificações passaram.");
    }
}
