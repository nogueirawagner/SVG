using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SVG.App.Interface;
using SVG.App.Interfaces;
using SVG.Domain.Configurations.Interface;
using SVG.Domain.Entities;
using SVG.Domain.Entities.Identity;
using SVG.WebApp.Configurations;
using System.Text.RegularExpressions;

namespace SVG.WebApp.Controllers
{
  public class AuthController : Controller
  {
    private readonly IUsuarioAppService _usuarioAppService;
    private readonly IOperadorAppService _operadorAppService;
    private readonly IClaimsFactory _claimsFactory;
    private readonly IUserContext _userContext;
    private readonly ISessaoAppService _sessaoAppService;
    private readonly VerificacaoCadastro _verificacao;
    private const string CookieDesafio = "SVG.Cadastro";
    private static string Normalizar(string? login) => Regex.Replace(login ?? "", @"\D", "");

    public AuthController(
      IUsuarioAppService usuarioAppService,
      IClaimsFactory claimsFactory,
      IOperadorAppService operadorAppService,
      IUserContext userContext,
      ISessaoAppService sessaoAppService,
      VerificacaoCadastro verificacao
      )
    {
      _usuarioAppService = usuarioAppService;
      _claimsFactory = claimsFactory;
      _operadorAppService = operadorAppService;
      _userContext = userContext;
      _sessaoAppService = sessaoAppService;
      _verificacao = verificacao;
    }

    [HttpGet]
    public IActionResult Login()
    {
      if (_userContext.IsAuthenticated)
      {
        if (User.IsInRole("Admin"))
          return RedirectToAction("Index", "Operacao");

        if (User.IsInRole("Operador"))
          return RedirectToAction("OperacoesSVGAbertoOperador", "Operacao");
      }
      return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string login, string senha)
    {
      if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
      {
        ModelState.AddModelError("", "Informe login e senha.");
        return View();
      }

      // 🔹 normaliza matrícula
      var loginNormalizado = Regex.Replace(login, @"\D", "");

      var usuario = await _usuarioAppService.ValidarLogin(loginNormalizado, senha);
      if (usuario == null)
      {
        ModelState.AddModelError("", "Login ou senha inválidos.");
        return View();
      }

      var claims = _claimsFactory.CriarPrincipal(usuario);

      await HttpContext.SignInAsync(
          "Cookies",
          claims,
          new AuthenticationProperties
          {
            IsPersistent = true
          });

      var isOperador = usuario.Roles.Any(r => r.Role.Nome == "Operador");

      // 🔹 Redirecionamento por role
      if (isOperador)
      {
        return RedirectToAction(
            "OperacoesSVGAbertoOperador",
            "Operacao"
        );
      }
      else
      {
        // 🔹 Demais perfis
        return RedirectToAction("Index", "Operacao");
      }
    }

    public async Task<IActionResult> Logout()
    {
      await HttpContext.SignOutAsync("Cookies");
      return RedirectToAction("Login");
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult CriarUsuario() => View();

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarCadastro(string login)
    {
      login = Normalizar(login);
      if (login.Length == 0 || login.Length > 30 ||
          !_verificacao.PermitirInicio(login, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido"))
      {
        ModelState.AddModelError("", "Não foi possível iniciar a verificação. Aguarde 15 minutos antes de tentar novamente.");
        return View("CriarUsuario");
      }
      var operadores = _operadorAppService.GetAll().ToList();
      var operador = operadores.FirstOrDefault(o => Normalizar(o.Matricula) == login);
      var admin = PegarUsuariosAdmin().Any(o => Normalizar(o.Matricula) == login);
      if ((!admin && operador == null) || await _usuarioAppService.ObterPorLoginAsync(login) != null)
      {
        ModelState.AddModelError("", "Não foi possível iniciar o cadastro para esta matrícula. Procure a administração.");
        return View("CriarUsuario");
      }
      // Administradores também respondem, mas não recebem uma seção fictícia.
      var desafio = _verificacao.Iniciar(login, admin ? null : operador, operadores, _sessaoAppService.GetAll());
      if (desafio == null)
      {
        ModelState.AddModelError("", "Não há dados suficientes para a verificação. Procure a administração.");
        return View("CriarUsuario");
      }
      Response.Cookies.Append(CookieDesafio, desafio.Value.Token, new CookieOptions
      {
        HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict,
        Path = "/Auth", MaxAge = TimeSpan.FromMinutes(10), IsEssential = true
      });
      Response.Headers.CacheControl = "no-store";
      ViewBag.Login = login;
      ViewBag.Perguntas = desafio.Value.Perguntas;
      return View("CriarUsuario");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult VerificarCadastro(string login, string[] respostas)
    {
      login = Normalizar(login);
      if (!_verificacao.Responder(Request.Cookies[CookieDesafio], login, respostas))
      {
        ModelState.AddModelError("", "Verificação não aprovada ou expirada. O cadastro não foi liberado. Aguarde 15 minutos para uma nova tentativa.");
        return View("CriarUsuario");
      }
      return CadastroView(login);
    }

    private IActionResult CadastroView(string login)
    {
      Response.Headers.CacheControl = "no-store";
      if (_verificacao.Aprovado(Request.Cookies[CookieDesafio], login))
      {
        ViewBag.Login = login;
        ViewBag.Aprovado = true;
        ViewBag.EhAdmin = PegarUsuariosAdmin().Any(o => Normalizar(o.Matricula) == login);
        var operador = _operadorAppService.GetAll().FirstOrDefault(o => Normalizar(o.Matricula) == login);
        ViewBag.Alcunha = operador?.Alcunha;
        ViewBag.NumericaDOE = operador?.NumericaDOE;
      }
      return View("CriarUsuario");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarUsuario(
    string login,
    string alcunha,
    int? numericaDOE,
    string senha,
    string senhaConfirmacao)
    {
      login = Normalizar(login);
      if (!_verificacao.Aprovado(Request.Cookies[CookieDesafio], login))
      {
        ModelState.AddModelError("", "Responda corretamente à verificação antes de definir a senha.");
        return View("CriarUsuario");
      }

      // Validação básica
      if (string.IsNullOrWhiteSpace(login))
      {
        ModelState.AddModelError("", "A matrícula é obrigatória.");
        return CadastroView(login);
      }

      if (string.IsNullOrWhiteSpace(senha))
      {
        ModelState.AddModelError("", "A senha é obrigatória.");
        return CadastroView(login);
      }

      // Validação da senha
      if (!Regex.IsMatch(
          senha,
          @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$"))
      {
        ModelState.AddModelError(
            "",
            "Senha não atende aos critérios de segurança.");

        return CadastroView(login);
      }

      if (senha != senhaConfirmacao)
      {
        ModelState.AddModelError("", "As senhas não conferem.");
        return CadastroView(login);
      }

      // Verifica se usuário já existe
      var usuarioExistente =
          await _usuarioAppService.ObterPorLoginAsync(login);

      if (usuarioExistente != null)
      {
        ModelState.AddModelError("", "Usuário já existente.");
        return CadastroView(login);
      }

      // Operadores
      var operadores = _operadorAppService
          .GetAll()
          .OrderBy(o => o.Nome)
          .ToList();

      // Administradores
      var admins = PegarUsuariosAdmin();

      // Verifica primeiro se é admin
      var admin = admins.FirstOrDefault(a =>
          !string.IsNullOrWhiteSpace(a.Matricula) &&
          Normalizar(a.Matricula) == login);

      var ehAdmin = admin != null;

      // Se não for admin, procura na base de operadores
      Operador operador = null;

      if (!ehAdmin)
      {
        operador = operadores.FirstOrDefault(o =>
            !string.IsNullOrWhiteSpace(o.Matricula) &&
            Normalizar(o.Matricula) == login);

        if (operador == null)
        {
          ModelState.AddModelError(
              "",
              "Matrícula não encontrada entre os operadores.");

          return CadastroView(login);
        }

        /*
         * Numérica e Nome de Guerra são obrigatórios
         * somente para operadores.
         */
        if (string.IsNullOrWhiteSpace(alcunha))
        {
          ModelState.AddModelError(
              "",
              "O nome de guerra é obrigatório.");

          return CadastroView(login);
        }

        if (!numericaDOE.HasValue || numericaDOE.Value <= 0)
        {
          ModelState.AddModelError(
              "",
              "A numérica é obrigatória.");

          return CadastroView(login);
        }
      }

      if (!_verificacao.Consumir(Request.Cookies[CookieDesafio], login))
      {
        ModelState.AddModelError("", "Verificação expirada ou já utilizada. Reinicie o cadastro.");
        return View("CriarUsuario");
      }

      try
      {
        Usuario usuario;

        if (ehAdmin)
        {
          /*
           * Admin não possui Numérica nem Nome de Guerra.
           */
          usuario = new Usuario
          {
            Login = login,
            Nome = admin.Nome,
            Ativo = true
          };
        }
        else
        {
          /*
           * Atualiza os dados do operador.
           * Caso tenham sido corrigidos na tela,
           * sobrescrevemos os valores atuais.
           */
          operador.Alcunha = alcunha.Trim();
          operador.NumericaDOE = numericaDOE.Value;

          _operadorAppService.Update(operador);

          usuario = new Usuario
          {
            Login = login,
            Nome = operador.Nome,
            Ativo = true,
            Operador = operador
          };
        }

        await _usuarioAppService
            .CriarUsuarioComSenhaAsync(usuario, senha);
      }
      catch (Exception ex)
      {
        ModelState.AddModelError("", ex.Message);
        return CadastroView(login);
      }

      TempData["Mensagem"] =
          "Usuário criado com sucesso. Você já pode entrar no sistema.";

      return RedirectToAction("Login");
    }

    private List<Operador> PegarUsuariosAdmin()
    {
      var usuarios = new List<Operador>
      {
        new Operador
        {
            Matricula = "632368",
            Nome = "Tilia Rumi Okahara",
            SessaoID = 1
        },

        new Operador
        {
            Matricula = "784052",
            Nome = "Patricia Araujo Ribeiro",
            SessaoID = 1
        },

        new Operador
        {
            Matricula = "2352516",
            Nome = "Rebeca Severo Limongi",
            SessaoID = 1
        },

        new Operador
        {
            Matricula = "23256",
            Nome = "Marlucia da Conceição Teixeira",
            SessaoID = 1
        }
      };

      return usuarios;
    }
  }
}
