using System.Text.Json.Nodes;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using SVG.Infra.Services;

var root = Path.GetFullPath(args.Length > 0 ? args[0] : ".");
var dir = args.Length > 1 ? Path.GetFullPath(args[1]) : Path.Combine(root,"artifacts/etl-selecao-sor-20261206");
var config = JsonNode.Parse(File.ReadAllText(Path.Combine(root,"SVG.WebApp/appsettings.json")), documentOptions:new JsonDocumentOptions{CommentHandling=JsonCommentHandling.Skip,AllowTrailingCommas=true})!;
var key=config["GoogleMaps"]?["ApiKey"]?.GetValue<string>();
if(string.IsNullOrWhiteSpace(key)) throw new Exception("Chave GoogleMaps:ApiKey ausente.");
var sourceFile = args.Length > 2 ? args[2] : "consolidacao.json";
var source=JsonNode.Parse(File.ReadAllText(Path.Combine(dir,sourceFile)))!;
var results=new JsonArray();
var pointsPath=Path.Combine(dir,"coordenadas-pontos.json");
var resolvedPoints=File.Exists(pointsPath)
    ? JsonNode.Parse(File.ReadAllText(pointsPath))!.AsArray().Where(x=>x?["status"]?.GetValue<string>()=="coordenadas_do_ponto").Select(x=>x!["referencia"]!.GetValue<string>()).ToHashSet()
    : new HashSet<string>();
using var client=new HttpClient(new NoReverseHandler { InnerHandler=new HttpClientHandler{AllowAutoRedirect=false} });
var service=new GoogleMapsService(client,key);
foreach(var record in source["registros"]!.AsArray())
{
    var p=record!["proposta"]!;
    var reference=record["referencia"]!.GetValue<string>();
    if(p["Latitude"]!=null && p["Longitude"]!=null) continue;
    if(resolvedPoints.Contains(reference) || record["foraCargaMultiendereco"]?.GetValue<bool>()==true) continue;
    var link=p["Link_Endereco_Alvo"]?.GetValue<string>();
    if(string.IsNullOrWhiteSpace(link)) continue;
    var entry=new JsonObject { ["referencia"]=reference,["link"]=link,["consultadoEm"]=DateTimeOffset.UtcNow.ToString("O") };
    try {
        var location=await service.ResolverAsync(link);
        entry["status"]="retorno_api";
        entry["resultado"]=JsonSerializer.SerializeToNode(location);
    } catch(Exception ex) when(ex is ValidationException or HttpRequestException or TaskCanceledException) {
        entry["status"]="pendente";
        entry["motivo"]=ex is ValidationException ? ex.Message : "Falha de conexão na consulta.";
    }
    results.Add(entry);
    File.WriteAllText(Path.Combine(dir,"coordenadas-api.json"),results.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine(reference+": "+entry["status"]+" "+entry["motivo"]);
}

sealed class NoReverseHandler:DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
    {
        if(request.RequestUri!.Host=="places.googleapis.com" && request.Content!=null) {
            var body=JsonNode.Parse(await request.Content.ReadAsStringAsync(cancellationToken));
            var text=body?["textQuery"]?.GetValue<string>() ?? "";
            if(Regex.IsMatch(text,@"^\s*[+-]?\d+(?:\.\d+)?\s*,\s*[+-]?\d+(?:\.\d+)?\s*$") || Regex.IsMatch(text,@"\d\s*°"))
                throw new ValidationException("Link aponta para coordenadas: análise manual, sem geocodificação reversa conforme regra do usuário.");
        }
        return await base.SendAsync(request,cancellationToken);
    }
}
