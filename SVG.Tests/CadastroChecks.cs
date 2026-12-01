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
using SVG.Domain.Interfaces.Repositories;
using SVG.Domain.Interfaces.Services;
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
        var recovery = verification.Iniciar("1001", operators[0], operators, sections, FinalidadeVerificacao.AlterarSenha)!.Value;
        Check(!verification.Responder(recovery.Token, "1001", Answers(recovery.Perguntas)), "Desafio de recuperação aceito no cadastro.");
        Check(verification.Responder(recovery.Token, "1001", Answers(recovery.Perguntas), FinalidadeVerificacao.AlterarSenha), "Recuperação correta rejeitada.");
        Check(!verification.Consumir(recovery.Token, "1001"), "Aprovação de recuperação consumida como cadastro.");
        Check(verification.Consumir(recovery.Token, "1001", FinalidadeVerificacao.AlterarSenha), "Recuperação não consumida.");
        var cadastro = verification.Iniciar("1001", operators[0], operators, sections)!.Value;
        verification.Responder(cadastro.Token, "1001", Answers(cadastro.Perguntas));
        Check(!verification.Consumir(cadastro.Token, "1001", FinalidadeVerificacao.AlterarSenha), "Cadastro autorizou recuperação.");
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
        // Verifica que a recuperação persiste o hash e invalida a senha anterior.
        var account = new Usuario { ID = 99, Login = "teste", Ativo = true, PasswordHash = "hash:Antiga!1" };
        var persisted = 0;
        var repository = Proxy<IUsuarioRepository>((method, args) => {
            if (method is "ObterPorIdAsync" or "ObterPorLoginAsync") return Task.FromResult<Usuario?>(account);
            if (method == "Update") { persisted++; return null; }
            throw new Exception("Repositório: " + method);
        });
        var passwords = Proxy<IPasswordService>((method, args) => method == "Hash"
            ? "hash:" + (string)args![1]!
            : ((Usuario)args![0]!).PasswordHash == "hash:" + (string)args[1]!);
        var domain = new UsuarioService(repository, passwords, Proxy<IRoleRepository>((m, a) => null));
        await domain.RedefinirSenhaAsync(99, "Nova!123");
        Check(persisted == 1 && account.PasswordHash == "hash:Nova!123", "Hash não persistido.");
        Check(await domain.ValidarLogin("teste", "Antiga!1") == null && await domain.ValidarLogin("teste", "Nova!123") != null, "Senha anterior continua válida.");
        account.Ativo = false;
        try { await domain.RedefinirSenhaAsync(99, "Outra!123"); throw new Exception("Inativo aceito."); }
        catch (InvalidOperationException) { Check(persisted == 1, "Usuário inativo foi modificado."); }

        var writes = 0;
        var phoneWrites = 0;
        var resets = 0;
        var accounts = new Dictionary<string, Usuario> {
            ["1002"] = new Usuario { ID = 2, Login = "1002", Ativo = true },
            ["1003"] = new Usuario { ID = 3, Login = "1003", Ativo = true },
            ["1004"] = new Usuario { ID = 4, Login = "1004", Ativo = false }
        };
        var users = Proxy<IUsuarioAppService>((method, args) => {
            if (method == "ObterPorLoginAsync") return Task.FromResult(accounts.GetValueOrDefault((string)args![0]!));
            if (method == "CriarUsuarioComSenhaAsync") {
                writes++;
                var user = (Usuario)args![0]!;
                accounts.Add(user.Login, user);
                return Task.CompletedTask;
            }
            if (method == "RedefinirSenhaAsync") {
                Check((int)args![0]! == 3 && (string)args[1]! == "Nova!123", "Conta ou senha incorreta na recuperação.");
                resets++; return Task.CompletedTask;
            }
            throw new Exception("Chamada inesperada: " + method);
        });
        var ops = Proxy<IOperadorAppService>((method, args) => {
            if (method == "GetAll") return operators;
            if (method == "Update") { phoneWrites++; return null; }
            throw new Exception("Operadores: " + method);
        });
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
        Check(loginHtml.IndexOf("/Auth/AlterarSenha") > loginHtml.IndexOf("/Auth/CriarUsuario"), "Link de alteração ausente ou fora de ordem.");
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
        Check(html.Contains("name=\"telefone\"") && html.Contains("autocomplete=\"tel\""), "Telefone ausente do cadastro.");
        foreach (var phone in new[] { "", "123", "telefone", "(61) 99999-9999abc" })
        {
            var invalidPhone = await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"), ("alcunha", "Nome 1"), ("numericaDOE", "1"), ("telefone", phone));
            Check(writes == 0 && phoneWrites == 0 && WebUtility.HtmlDecode(await invalidPhone.Content.ReadAsStringAsync()).Contains("telefone válido"), "Telefone inválido permitiu gravar cadastro.");
        }
        var created = await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"), ("alcunha", "Nome 1"), ("numericaDOE", "1"), ("telefone", "(61) 99999-9999"));
        Check(created.StatusCode == HttpStatusCode.Redirect && writes == 1, "Cadastro aprovado falhou.");
        await Post("CriarUsuario", html, ("login", "1001"), ("senha", "Abc!123"), ("senhaConfirmacao", "Abc!123"));
        Check(writes == 1, "Replay criou outro usuário.");
        Check(phoneWrites == 1 && operators[0].Telefone == "61999999999", "Telefone não foi salvo no operador.");
        var duplicate = await Post("IniciarCadastro", html, ("login", "1.001"));
        var duplicateHtml = WebUtility.HtmlDecode(await duplicate.Content.ReadAsStringAsync());
        Check(duplicateHtml.Contains("matrícula já possui login") && !duplicateHtml.Contains("<legend"), "Matrícula existente não identificada antes das perguntas.");

        var recoveryHtml = await client.GetStringAsync("/Auth/AlterarSenha");
        Check(!recoveryHtml.Contains("name=\"senha\"") && recoveryHtml.Contains("IniciarAlteracaoSenha"), "Recuperação expõe senha antes da verificação.");
        var direct = await Post("AlterarSenha", recoveryHtml, ("login", "1003"), ("senha", "Nova!123"), ("senhaConfirmacao", "Nova!123"));
        Check(resets == 0 && !(await direct.Content.ReadAsStringAsync()).Contains("name=\"senha\""), "Recuperação direta aceita.");
        foreach (var action in new[] { "IniciarAlteracaoSenha", "VerificarAlteracaoSenha", "AlterarSenha" })
        {
            var response = await client.PostAsync("/Auth/" + action, new FormUrlEncodedContent(new Dictionary<string, string> { ["login"] = "1003" }));
            Check(response.StatusCode == HttpStatusCode.BadRequest, "Recuperação sem antiforgery aceita.");
        }
        foreach (var login in new[] { "1004", "9999" })
        {
            var rejected = await Post("IniciarAlteracaoSenha", recoveryHtml, ("login", login));
            Check(!(await rejected.Content.ReadAsStringAsync()).Contains("<legend"), "Usuário ausente ou inativo recebeu desafio.");
        }
        string[] Questions(string page) => Regex.Matches(page, "<legend[^>]*>\\d+\\. (.*?)</legend>")
            .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value)).ToArray();
        var wrongStart = await Post("IniciarAlteracaoSenha", recoveryHtml, ("login", "1002"));
        var wrongHtml = await wrongStart.Content.ReadAsStringAsync();
        var wrongAnswers = Answers(Questions(wrongHtml));
        Check(wrongAnswers.Length == 4, "Recuperação não possui quatro perguntas.");
        wrongAnswers[0] = wrongAnswers[0] == "sim" ? "nao" : "sim";
        var rejectedAnswers = await Post("VerificarAlteracaoSenha", wrongHtml,
            wrongAnswers.Select((a, i) => ($"respostas[{i}]", a)).Append(("login", "1002")).ToArray());
        Check(!(await rejectedAnswers.Content.ReadAsStringAsync()).Contains("name=\"senha\""), "Erro liberou a nova senha.");
        var retryAnswers = await Post("VerificarAlteracaoSenha", wrongHtml,
            Answers(Questions(wrongHtml)).Select((a, i) => ($"respostas[{i}]", a)).Append(("login", "1002")).ToArray());
        Check(!(await retryAnswers.Content.ReadAsStringAsync()).Contains("name=\"senha\""), "Tentativa errada foi reutilizada.");
        var resetStart = await Post("IniciarAlteracaoSenha", recoveryHtml, ("login", "1.003"));
        recoveryHtml = await resetStart.Content.ReadAsStringAsync();
        var approvedReset = await Post("VerificarAlteracaoSenha", recoveryHtml,
            Answers(Questions(recoveryHtml)).Select((a, i) => ($"respostas[{i}]", a)).Append(("login", "1003")).ToArray());
        recoveryHtml = await approvedReset.Content.ReadAsStringAsync();
        Check(recoveryHtml.Contains("name=\"senha\"") && recoveryHtml.Contains("Repetir nova senha") && !recoveryHtml.Contains("name=\"telefone\""), "Tela de nova senha incorreta.");
        foreach (var pair in new[] { ("fraca", "fraca"), ("Nova!123", "Outra!123") })
        {
            var invalid = await Post("AlterarSenha", recoveryHtml, ("login", "1003"), ("senha", pair.Item1), ("senhaConfirmacao", pair.Item2));
            Check(resets == 0 && (await invalid.Content.ReadAsStringAsync()).Contains("name=\"senha\""), "Senha inválida aceita ou aprovação perdida.");
        }
        await Post("AlterarSenha", recoveryHtml, ("login", "1002"), ("senha", "Nova!123"), ("senhaConfirmacao", "Nova!123"));
        Check(resets == 0, "Aprovação transferida para outra matrícula.");
        var reset = await Post("AlterarSenha", recoveryHtml, ("login", "1003"), ("senha", "Nova!123"), ("senhaConfirmacao", "Nova!123"));
        Check(reset.StatusCode == HttpStatusCode.Redirect && resets == 1, "Senha não alterada após aprovação.");
        await Post("AlterarSenha", recoveryHtml, ("login", "1003"), ("senha", "Nova!123"), ("senhaConfirmacao", "Nova!123"));
        Check(resets == 1, "Aprovação de recuperação reutilizada.");
        var successHtml = WebUtility.HtmlDecode(await client.GetStringAsync("/Auth/Login"));
        Check(successHtml.Contains("Senha alterada com sucesso"), "Confirmação de alteração ausente no login.");
        await app.StopAsync();
        Console.WriteLine($"Cadastro: {count} verificações passaram.");
    }
}
