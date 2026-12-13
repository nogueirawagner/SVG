using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SVG.Domain.Interfaces.Services;

namespace SVG.WebApp.Controllers;
/*
[Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class EnderecosMapsController(IGoogleEnderecosService service,ILogger<EnderecosMapsController> logger) : Controller
{
    [HttpGet]
    public Task<IActionResult> Sugerir(string texto,string sessao,CancellationToken cancellationToken) =>
        Consultar(async()=>await service.SugerirAsync(texto,sessao,cancellationToken));
    [HttpGet]
    public Task<IActionResult> Selecionar(string placeId,string sessao,CancellationToken cancellationToken) =>
        Consultar(async()=>await service.ObterAsync(placeId,sessao,cancellationToken));
    private async Task<IActionResult> Consultar(Func<Task<object>> acao)
    {
        try { return Json(await acao()); }
        catch(ValidationException ex){return BadRequest(new {mensagem=ex.Message});}
        catch(OperationCanceledException){return StatusCode(503,new {mensagem="A consulta demorou para responder. Tente novamente."});}
        catch(Exception ex){logger.LogWarning(ex,"Falha na pesquisa de endereço Google Maps");return StatusCode(503,new {mensagem="A pesquisa de endereços está indisponível. Tente novamente."});}
    }
}
*/