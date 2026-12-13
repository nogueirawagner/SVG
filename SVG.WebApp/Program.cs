using Microsoft.AspNetCore.Mvc;
using SimpleInjector;
using SimpleInjector.Lifestyles;
using SVG.Infra.Context.SQLServer;
using SVG.IoC;
using SVG.WebApp.AutoMapper;
using SVG.WebApp.Configurations;

var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options => options.Filters.Add<ApplicationCultureFilter>());

var container = new Container();
container.Options.DefaultScopedLifestyle = new AsyncScopedLifestyle();
builder.Services.AddSimpleInjector(container, options => options.AddAspNetCore().AddControllerActivation());
var config = AutoMapperConfig.RegisterMappings();
container.RegisterInstance(config.CreateMapper());

// Fora de wwwroot: os anexos só são servidos por ações autenticadas.
var raizAnexos = builder.Configuration["ArmazenamentoAnexos:Raiz"] ?? builder.Environment.ContentRootPath;
// No repositório, a documentação fica ao lado de SVG.WebApp; na publicação, dentro da raiz da aplicação.
var raizAplicacao = builder.Environment.ContentRootPath;
var pastaPai = Directory.GetParent(raizAplicacao)?.FullName;
var raizProjeto = pastaPai != null && File.Exists(Path.Combine(pastaPai, "SVG.sln")) ? pastaPai : raizAplicacao;
var raizPdf = builder.Configuration["PlanejamentoPdf:Raiz"] ?? Path.Combine(raizProjeto, "Documentacao", "Planejamento Operacoes");
container.RegisterInstance<SVG.Domain.Interfaces.Services.IArmazenamentoPlanejamentoPdf>(
    new SVG.Infra.Storage.ArmazenamentoPlanejamentoPdfLocal(raizPdf, raizAnexos));
container.RegisterInstance<SVG.Domain.Interfaces.Services.IArmazenamentoAnexos>(
    new SVG.Infra.Storage.ArmazenamentoAnexosLocal(raizAnexos));
container.RegisterInstance<SVG.Domain.Interfaces.Services.IGoogleMapsService>(
    new SVG.Infra.Services.GoogleMapsService(new HttpClient(new HttpClientHandler
    { AllowAutoRedirect = false, UseCookies = false })
    { Timeout = TimeSpan.FromSeconds(12) }, builder.Configuration["GoogleMaps:ApiKey"]));
//container.RegisterInstance<SVG.Domain.Interfaces.Services.IGoogleEnderecosService>(
//    new SVG.Infra.Services.GoogleEnderecosService(new HttpClient(new HttpClientHandler
//    { AllowAutoRedirect = false, UseCookies = false })
//    { Timeout = TimeSpan.FromSeconds(12) }, builder.Configuration["GoogleMaps:ApiKey"]));
container.RegisterInstance<SVG.Domain.Interfaces.Services.IArmazenamentoRascunhoPlanejamento>(
    new SVG.Infra.Storage.ArmazenamentoRascunhoPlanejamentoLocal(
        builder.Configuration["PlanejamentoRascunhos:Raiz"] ?? Path.Combine(raizAnexos, "RascunhosPlanejamento")));
BootStrapper.RegisterServices(container);
container.RegisterInstance(new VerificacaoCadastro(
    new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions()), TimeProvider.System));

builder.Services
    .AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
      options.LoginPath = "/Auth/Login";
      options.LogoutPath = "/Auth/Logout";
      options.AccessDeniedPath = "/Auth/Login";
      options.ExpireTimeSpan = TimeSpan.FromHours(8);
      options.SlidingExpiration = true;
      options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
      options.Cookie.HttpOnly = true;
      options.Cookie.SameSite = SameSiteMode.Lax;
    });


builder.Services.AddAntiforgery(options =>
{
  options.Cookie.HttpOnly = true;
  options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
  options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.Configure<CookieTempDataProviderOptions>(options =>
{
  options.Cookie.HttpOnly = true;
  options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
  options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddMemoryCache();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>(); // Específico do projeto Web.

var app = builder.Build();
app.Services.UseSimpleInjector(container);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Rotas MVC (controllers)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");
app.MapControllers();

//app.MapRazorPages();

container.Verify();

app.Run();
