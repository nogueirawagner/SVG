using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SVG.App.Interface;
using SVG.App.Interfaces;
using SVG.App.ViewModels;
using SVG.Domain.TiposEstruturados.Planejamento;
using SVG.Domain.TiposEstruturados.Enums;
using SVG.WebApp.Configurations;

namespace SVG.WebApp.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PlanejamentoController(IPlanejamentoAppService service, IOperadorAppService operadores,
    IViaturaAppService viaturas, ISessaoAppService sessoes, IUserContext usuario, ILogger<PlanejamentoController> logger, SVG.Domain.Interfaces.Services.IArmazenamentoAnexos armazenamento,
    SVG.Domain.Interfaces.Services.IGoogleMapsService googleMaps, IPlanejamentoDocumentoAppService documentos,
    SVG.Domain.Interfaces.Services.IArmazenamentoRascunhoPlanejamento rascunhos) : Controller
{
    [HttpGet]
    public IActionResult Index(string? termo, bool minhaSecao=false, int? secaoId=null,
        string? responsavel=null, string? situacao=null, DateTime? dataInicial=null, DateTime? dataFinal=null)
    {
        ViewBag.RascunhoNovo=usuario.OperadorId.HasValue && rascunhos.Existe(ChaveRascunho,0);
        ViewBag.Termo=termo; ViewBag.MinhaSecao=minhaSecao;
        ViewBag.Sessoes=sessoes.GetAll().OrderBy(s=>s.Nome).Select(s=>new SelectListItem(s.Nome,s.ID.ToString(),s.ID==secaoId)).ToList();
        ViewBag.Responsavel=responsavel; ViewBag.Situacao=situacao;
        ViewBag.DataInicial=dataInicial?.ToString("yyyy-MM-dd"); ViewBag.DataFinal=dataFinal?.ToString("yyyy-MM-dd");
        if (dataInicial.HasValue && dataFinal.HasValue && dataInicial.Value.Date>dataFinal.Value.Date)
            ModelState.AddModelError("dataFinal","A data final deve ser igual ou posterior à data inicial.");
        if (!string.IsNullOrEmpty(situacao) && situacao!="Rascunho" && situacao!="Finalizado")
            ModelState.AddModelError("situacao","Selecione uma situação válida.");
        ViewBag.Resultados=service.BuscarAlvos(termo??"");
        var secao=usuario.OperadorId.HasValue?operadores.GetById(usuario.OperadorId.Value)?.SessaoID:null;
        if(minhaSecao && !secaoId.HasValue && secao==null)
        {
            ViewBag.Aviso="Seu usuário não possui operador/seção associado.";
            return View(Array.Empty<XPlanejamentoResumo>());
        }
        if (!ModelState.IsValid) return View(Array.Empty<XPlanejamentoResumo>());
        return View(service.Listar(secaoId ?? (minhaSecao?secao:null),new XPlanejamentoFiltro(responsavel,situacao,dataInicial,dataFinal)));
    }
    [HttpGet]
    public IActionResult Mapa() => View(service.ListarMapa());

    [HttpGet]
    public IActionResult BuscarAlvos(string? termo) => Json(service.BuscarAlvos(termo??""));
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin,Operador")]
    public async Task<IActionResult> CoordenadasMaps(string link, CancellationToken cancellationToken)
    {
        if(!usuario.OperadorId.HasValue) return Forbid();
        try { return Json(await googleMaps.ResolverAsync(link, cancellationToken)); }
        catch(ValidationException ex) { return BadRequest(new { mensagem=ex.Message }); }
    }
    [HttpGet]
    public IActionResult Alvo(int id)
    {
        var alvo=service.ObterAlvo(id); return alvo==null?NotFound():View(alvo);
    }
    [HttpGet]
    public IActionResult Foto(int id)
    {
        var foto=service.ObterFoto(id);
        if(foto==null) return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        var stream=armazenamento.Abrir(foto.Caminho);
        return stream==null?NotFound():File(stream,foto.TipoMime,enableRangeProcessing:true);
    }
    [HttpGet]
    public IActionResult Detalhes(int id)
    {
        var p=service.Obter(id); if(p==null)return NotFound();
        ViewBag.PodeEditar=p.Situacao=="Rascunho" && usuario.OperadorId.HasValue && (usuario.IsAdmin || p.CriadorOperadorID==usuario.OperadorId);
        return View(p);
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin,Operador")]
    public IActionResult Excluir(int id,string versao)
    {
        if(!usuario.OperadorId.HasValue)return Forbid();
        try
        {
            service.Excluir(id,versao,new XAutorPlanejamento(usuario.OperadorId.Value,usuario.IsAdmin));
            try { rascunhos.ExcluirPlanejamento(id); }
            catch(Exception ex)
            {
                logger.LogError(ex,"Planejamento excluído, mas houve falha ao limpar cópias de recuperação {ID}",id);
                TempData["Erro"]="O planejamento foi excluído, mas não foi possível limpar todas as cópias de recuperação.";
            }
            TempData["Sucesso"]="Planejamento excluído. Os cadastros dos alvos foram preservados.";
        }
        catch(KeyNotFoundException){return NotFound();}
        catch(UnauthorizedAccessException){return Forbid();}
        catch(ValidationException ex){TempData["Erro"]=ex.Message;}
        catch(Exception ex)
        {
            logger.LogError(ex,"Falha ao excluir planejamento {PlanejamentoID}",id);
            TempData["Erro"]="Não foi possível excluir o planejamento. Atualize a listagem e tente novamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult GerarPdf(int id)
    {
        try
        {
            var urlBase=$"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            var documento=documentos.GerarPdf(id,urlBase);
            if(documento==null) return NotFound();
            Response.Headers["X-Content-Type-Options"]="nosniff";
            return File(documento.Conteudo,"application/pdf",documento.NomeArquivo);
        }
        catch(ValidationException ex) { TempData["ErroPdf"]=ex.Message; }
        catch(Exception ex)
        {
            logger.LogError(ex,"Falha ao gerar PDF do planejamento {PlanejamentoID}",id);
            TempData["ErroPdf"]="Não foi possível gerar o PDF. Tente novamente ou contate o administrador.";
        }
        return RedirectToAction(nameof(Detalhes),new{id});
    }

    [HttpGet]
    public IActionResult Anexo(int id)
    {
        var anexo=service.ObterAnexo(id); if(anexo==null)return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        var stream=armazenamento.Abrir(anexo.Caminho);
        return stream==null?NotFound():File(stream,anexo.TipoMime,anexo.NomeArquivo,enableRangeProcessing:true);
    }
    [HttpGet]
    public IActionResult Midia(int id)
    {
        var anexo=service.ObterAnexo(id); if(anexo==null)return NotFound();
        if(anexo.TipoMime is not ("image/png" or "image/jpeg" or "video/mp4" or "video/webm"))return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        var stream=armazenamento.Abrir(anexo.Caminho);
        return stream==null?NotFound():File(stream,anexo.TipoMime,enableRangeProcessing:true);
    }
    [HttpGet]
    public IActionResult AnexoAlvo(int id)
    {
        var anexo=service.ObterAnexoAlvo(id); if(anexo==null)return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        var stream=armazenamento.Abrir(anexo.Caminho);
        return stream==null?NotFound():File(stream,anexo.TipoMime,anexo.NomeArquivo,enableRangeProcessing:true);
    }
    [HttpGet, Authorize(Roles="Admin,Operador")]
    public IActionResult Criar()
    {
        if(!usuario.OperadorId.HasValue) return SemOperador();
        Combos(); return View("Editar", new PlanejamentoViewModel());
    }
    [HttpGet, Authorize(Roles="Admin,Operador")]
    public IActionResult Editar(int id)
    {
        var p=service.Obter(id); if(p==null)return NotFound();
        if(!usuario.OperadorId.HasValue)return SemOperador();
        if(!usuario.IsAdmin && p.CriadorOperadorID!=usuario.OperadorId)return Forbid();
        if(p.Situacao!="Rascunho") return RedirectToAction(nameof(Detalhes),new{id});
        ViewBag.AnexosPlanejamento=p.Anexos;
        Combos(); return View(service.PrepararEdicao(id));
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin,Operador")]
    [RequestSizeLimit(105 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit=105 * 1024 * 1024, ValueCountLimit=5000)]
    public async Task<IActionResult> Salvar(PlanejamentoViewModel model, bool finalizar=false)
    {
        if(!usuario.OperadorId.HasValue)return SemOperador();
        var fotos=new List<XAnexoAlvoEntrada>();
        var anexos=new List<XArquivoPlanejamentoEntrada>();
        try
        {
            foreach(var file in Request.Form.Files.Where(f=>f.Length>0))
            {
                if(file.Name.StartsWith("AnexosPlanejamento_",StringComparison.Ordinal))
                {
                    if(!int.TryParse(file.Name["AnexosPlanejamento_".Length..],out var codigo)
                        || !Enum.IsDefined(typeof(XSubgrupoImagemPlanejamento),codigo))
                        throw new ValidationException("Subgrupo de imagem inválido.");
                    if(file.Length>50*1024*1024)throw new ValidationException("Cada anexo pode ter até 50 MB.");
                    using var arquivo=new MemoryStream();await file.CopyToAsync(arquivo);
                    anexos.Add(new(file.FileName,arquivo.ToArray(),(XSubgrupoImagemPlanejamento)codigo));continue;
                }
                var principal=file.Name.StartsWith("Foto_");
                var prefixo=principal?"Foto_":"AnexosAlvo_";
                if(!file.Name.StartsWith(prefixo) || !int.TryParse(file.Name[prefixo.Length..],out var index))
                    throw new ValidationException("Campo de anexo inválido.");
                if(file.Length>(principal?5L:50L)*1024*1024) throw new ValidationException("Foto principal: até 5 MB. Demais anexos: até 50 MB.");
                using var memory=new MemoryStream(); await file.CopyToAsync(memory);
                fotos.Add(new XAnexoAlvoEntrada(index,file.FileName,memory.ToArray(),principal));
            }
            model.Link_Endereco_Alvo=string.IsNullOrWhiteSpace(model.Link_Endereco_Alvo)?null:model.Link_Endereco_Alvo.Trim();
            if(model.Link_Endereco_Alvo!=null)
            {
                try
                {
                    var ponto=await googleMaps.ResolverAsync(model.Link_Endereco_Alvo, HttpContext.RequestAborted);
                    if (!string.IsNullOrWhiteSpace(model.GoogleMapsPlaceIdConfirmado) && ponto.PlaceId != model.GoogleMapsPlaceIdConfirmado)
                        ModelState.AddModelError(nameof(model.Link_Endereco_Alvo), "O local retornado mudou. Confira e confirme novamente o endereço.");
                    if (!ponto.RequerConfirmacao || ponto.PlaceId == model.GoogleMapsPlaceIdConfirmado)
                    {
                        model.Latitude=ponto.Latitude; model.Longitude=ponto.Longitude;
                        ModelState.Remove(nameof(model.Latitude)); ModelState.Remove(nameof(model.Longitude));
                    }
                    // Sem confirmação do resultado por nome, preserva os valores manuais.

                }
                catch(ValidationException ex)
                {
                    if (!string.IsNullOrWhiteSpace(model.GoogleMapsPlaceIdConfirmado))
                        ModelState.AddModelError(nameof(model.Link_Endereco_Alvo), ex.Message);
                    // Quando o Maps não resolve, valida os valores manuais enviados.
                }
            }
            // Uma única mensagem por coordenada, inclusive quando a conversão do formulário falha.
            ModelState.Remove(nameof(model.Latitude));
            ModelState.Remove(nameof(model.Longitude));
            if(!model.Latitude.HasValue || model.Latitude < -90 || model.Latitude > 90)
                ModelState.AddModelError(nameof(model.Latitude), "Informe a latitude entre -90 e 90.");
            if(!model.Longitude.HasValue || model.Longitude < -180 || model.Longitude > 180)
                ModelState.AddModelError(nameof(model.Longitude), "Informe a longitude entre -180 e 180.");
            if(ModelState.IsValid)
            {
                var id=service.Salvar(model,new XAutorPlanejamento(usuario.OperadorId.Value,usuario.IsAdmin),fotos,finalizar,anexos);
                var revisao=Request.Form["__rascunhoRevisao"].ToString();
                try { if(!string.IsNullOrEmpty(revisao))rascunhos.Excluir(ChaveRascunho,model.ID,revisao); }
                catch(Exception ex) { logger.LogWarning(ex,"Falha ao limpar cópia de recuperação do planejamento {ID}",model.ID); }
                TempData["RascunhoConcluido"]=Request.Form["__rascunhoLocal"].ToString();
                TempData["RascunhoConcluidoEm"]=DateTimeOffset.UtcNow.ToString("O");
                TempData["Sucesso"]=finalizar?"Planejamento finalizado. O registro está disponível para consulta.":"Rascunho salvo.";
                return RedirectToAction(nameof(Detalhes),new{id});
            }
        }
        catch(UnauthorizedAccessException) { return Forbid(); }
        catch(KeyNotFoundException) { return NotFound(); }
        catch(ValidationException ex) { ModelState.AddModelError("",ex.Message); }
        catch(Exception ex)
        {
            logger.LogError(ex,"Falha ao salvar planejamento {PlanejamentoID}",model.ID);
            ModelState.AddModelError("","Não foi possível salvar. Nenhuma gravação desta solicitação foi confirmada. Reabra o registro ou tente novamente.");
        }
        if(fotos.Count>0 || anexos.Count>0)ModelState.AddModelError("","Selecione novamente fotos e anexos antes de reenviar o formulário.");
        // Nomes do alvo existente vêm do servidor, nunca do navegador.
        foreach(var alvo in (model.Alvos ??= new()).Where(a=>a.AlvoID.HasValue))
        {
            var existente=service.ObterAlvo(alvo.AlvoID!.Value);
            alvo.Nome=existente?.Nome??"Alvo não encontrado";
        }
        if(model.ID>0)ViewBag.AnexosPlanejamento=service.Obter(model.ID)?.Anexos;
        Combos(); return View("Editar",model);
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin,Operador")]
    [RequestSizeLimit(105 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit=105 * 1024 * 1024)]
    public async Task<IActionResult> CadastrarAlvo(XAlvoEntrada alvo)
    {
        if(!usuario.OperadorId.HasValue)return Forbid();
        if(!ModelState.IsValid)return BadRequest(new {mensagem="Confira os dados do alvo."});
        try
        {
            if(Request.Form.Files.Sum(f=>f.Length)>100L*1024*1024)return BadRequest(new {mensagem="Limite de 100 MB por cadastro."});
            var arquivos=new List<XAnexoAlvoEntrada>();
            foreach(var file in Request.Form.Files.Where(f=>f.Length>0))
            {
                if(file.Name!="Foto" && file.Name!="Anexos")return BadRequest();
                if(file.Length>50L*1024*1024)return BadRequest();
                using var memoria=new MemoryStream();await file.CopyToAsync(memoria);
                arquivos.Add(new(0,file.FileName,memoria.ToArray(),file.Name=="Foto"));
            }
            var id=service.CadastrarAlvo(alvo,new(usuario.OperadorId.Value,usuario.IsAdmin),arquivos);
            return Json(new {id,nome=alvo.Nome!.Trim()});
        }
        catch(ValidationException ex){return BadRequest(new {mensagem=ex.Message});}
        catch(UnauthorizedAccessException){return Forbid();}
        catch(Exception ex){logger.LogError(ex,"Falha ao cadastrar alvo independente");return StatusCode(500,new {mensagem="Não foi possível confirmar o cadastro. Pesquise o alvo antes de tentar novamente."});}
    }
    private string ChaveRascunho => string.IsNullOrWhiteSpace(usuario.Matricula)?usuario.UserName:usuario.Matricula;
    private IActionResult? VerificarRascunho(int id)
    {
        if(!usuario.OperadorId.HasValue)return Forbid();
        if(id<0)return BadRequest();
        if(id==0)return null;
        var p=service.Obter(id);
        if(p==null)return NotFound();
        if(!usuario.IsAdmin && p.CriadorOperadorID!=usuario.OperadorId)return Forbid();
        if(p.Situacao!="Rascunho")return Conflict(new { mensagem="O planejamento já foi finalizado. A cópia de recuperação não foi aplicada." });
        return null;
    }
    [HttpGet, Authorize(Roles="Admin,Operador")]
    public IActionResult RecuperarRascunho(int id)
    {
        var erro=VerificarRascunho(id);if(erro!=null)return erro;
        var r=rascunhos.Obter(ChaveRascunho,id);
        return r==null?NoContent():Json(r);
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Admin,Operador")]
    [RequestSizeLimit(105 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit=105 * 1024 * 1024, ValueCountLimit=5000)]
    public async Task<IActionResult> SalvarRascunhoAutomatico(int id)
    {
        var erro=VerificarRascunho(id);if(erro!=null)return erro;
        var form=await Request.ReadFormAsync();
        if(form.Files.Sum(f=>f.Length)>100L*1024*1024 || form.Files.Count>70)return BadRequest(new {mensagem="Os anexos ultrapassam o limite do rascunho."});
        var campos=form.Where(p=>p.Key!="__RequestVerificationToken" && p.Key!="__rascunhoRevisao" && p.Key!="__rascunhoLocal")
            .ToDictionary(p=>p.Key,p=>p.Value.Select(v=>v??"").ToArray());
        if(campos.Sum(p=>p.Key.Length+p.Value.Sum(v=>v.Length))>1024*1024)return BadRequest();
        if(id>0 && (!campos.TryGetValue("Versao",out var versao) || versao.FirstOrDefault()!=Convert.ToBase64String(service.Obter(id)!.Versao)))
            return Conflict(new {mensagem="O planejamento foi alterado em outra sessão. Reabra a edição antes de continuar."});
        var arquivos=new List<XArquivoRascunho>();
        foreach(var file in form.Files.Where(f=>f.Length>0))
        {
            if(file.Length>50L*1024*1024)return BadRequest();
            using var memoria=new MemoryStream();await file.CopyToAsync(memoria);
            // Cópias privadas; nunca servidas como conteúdo executável nem publicadas em wwwroot.
            arquivos.Add(new(file.Name,Path.GetFileName(file.FileName),file.ContentType,memoria.ToArray()));
        }
        try
        {
            var r=rascunhos.Salvar(ChaveRascunho,id,form["__rascunhoRevisao"],campos,arquivos);
            return Json(new {r.Revisao,r.AtualizadoEm});
        }
        catch(InvalidOperationException ex){return Conflict(new {mensagem=ex.Message});}
        catch(Exception ex){logger.LogError(ex,"Falha ao salvar cópia de recuperação {ID}",id);return StatusCode(500,new {mensagem="Não foi possível salvar o rascunho no servidor."});}
    }
    private IActionResult SemOperador()
    {
        TempData["Erro"]="Vincule seu usuário a um operador com seção para cadastrar planejamentos.";
        return RedirectToAction(nameof(Index));
    }
    private void Combos()
    {
        var listaOperadores=operadores.GetAll().OrderBy(o=>o.Nome).ToList();
        ViewBag.Operadores=listaOperadores.Select(o=>new SelectListItem(o.Nome,o.ID.ToString())).ToList();
        ViewBag.OperadoresPorSecao=listaOperadores.Select(o=>new { o.ID, o.SessaoID, o.Nome, o.Matricula }).ToList();
        ViewBag.Sessoes=sessoes.GetAll().OrderBy(s=>s.Nome).Select(s=>new SelectListItem(s.Nome,s.ID.ToString())).ToList();
        var listaViaturas=viaturas.GetAll().ToList();
        ViewBag.ViaturasSecoes=listaViaturas.ToDictionary(v=>v.ID.ToString(),v=>v.SessaoID);
        ViewBag.Viaturas=listaViaturas.Select(v=>new SelectListItem(string.IsNullOrWhiteSpace(v.Prefixo)?v.Placa:v.Prefixo,v.ID.ToString())).OrderBy(v=>v.Text).ToList();
    }
}
