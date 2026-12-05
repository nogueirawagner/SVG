using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using SVG.Infra.Services;

// Comando provisório e explícito. Não instancia DbContext nem aplica migrations.
public static class PlanejamentoEtlMaps
{
    public static async Task Run(string entrada, string saida)
    {
        var options=new JsonSerializerOptions { WriteIndented=true, Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        var documento=JsonNode.Parse(await File.ReadAllTextAsync(entrada))!.AsObject();
        using var config=JsonDocument.Parse(await File.ReadAllTextAsync("SVG.WebApp/appsettings.json"));
        var chave=config.RootElement.GetProperty("GoogleMaps").GetProperty("ApiKey").GetString();
        if(string.IsNullOrWhiteSpace(chave)) throw new InvalidOperationException("GoogleMaps:ApiKey não configurada.");
        using var client=new HttpClient(new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false }) { Timeout=TimeSpan.FromSeconds(15) };
        var service=new GoogleMapsService(client,chave);
        var cachePath=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(saida))!,"api-cache.json");
        var cache=File.Exists(cachePath)?JsonNode.Parse(await File.ReadAllTextAsync(cachePath))!.AsObject():new JsonObject();
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(saida))!);
        var registros=documento["documentos"]!.AsArray();
        int consultas=0;
        foreach(var registro in registros)
        {
            var r=registro!.AsObject();
            var link=r["campos"]?["Link_Endereco_Alvo"]?["valor"]?.GetValue<string>();
            var conflito=r["pendencias"]!.AsArray().Any(p=>p!.GetValue<string>().Contains("Link do resumo diverge") || p.GetValue<string>().Contains("Dossiê complementar contém múltiplos") || p.GetValue<string>().Contains("Origem do link ambígua"));
            var separadoManual=r["foraEtapasAutomaticas"]?.GetValue<bool>()==true;
            var versaoConsolidada=r["registroPrincipal"] is {} principal && principal.GetValue<string>()!=r["referencia"]!.GetValue<string>();
            if(r["excluidoMultiplosEnderecos"]!.GetValue<bool>() || separadoManual || versaoConsolidada || conflito || string.IsNullOrWhiteSpace(link))
            {
                r["consultaMaps"]=new JsonObject { ["status"]="nao_consultado", ["motivo"]="Excluído, reservado para preenchimento manual, versão consolidada, link ausente ou conflito a conferir." };
                continue;
            }
            if(!cache.TryGetPropertyValue(link,out var resultado))
            {
                try
                {
                    var ponto=await service.ResolverAsync(link);
                    resultado=new JsonObject { ["status"]="retorno_api_pendente_conferencia", ["consultadoEmUtc"]=DateTimeOffset.UtcNow.ToString("O"),
                        ["PlaceId"]=ponto.PlaceId, ["Nome"]=ponto.Nome, ["Endereco"]=ponto.Endereco,
                        ["Referencia"]=string.Join(" — ",new[]{ponto.Nome,ponto.Endereco}.Where(s=>!string.IsNullOrWhiteSpace(s))),
                        ["Latitude"]=ponto.Latitude, ["Longitude"]=ponto.Longitude, ["RequerConfirmacao"]=ponto.RequerConfirmacao };
                }
                catch(ValidationException ex) { resultado=new JsonObject { ["status"]="pendencia_api", ["motivo"]=ex.Message }; }
                catch(Exception ex) when(ex is HttpRequestException or OperationCanceledException)
                { resultado=new JsonObject { ["status"]="pendencia_api", ["motivo"]="Consulta indisponível ou tempo excedido; repetir após conferência." }; }
                cache[link]=resultado;
                await File.WriteAllTextAsync(cachePath,cache.ToJsonString(options));
                consultas++;
                Console.WriteLine($"{r["referencia"]}: {resultado!["status"]} (consulta única {consultas})");
            }
            r["consultaMaps"]=resultado!.DeepClone();
            if(resultado["status"]!.GetValue<string>()=="retorno_api_pendente_conferencia")
                foreach(var campo in new[]{"Referencia","Latitude","Longitude"})r[campo]=resultado[campo]!.DeepClone();
            r["aprovadoParaCarga"]=false;
            documento["etapa"]=2;
            await File.WriteAllTextAsync(saida,documento.ToJsonString(options));
        }
        documento["etapa"]=2;
        documento["escopo"]="Texto e retorno da Places API via GoogleMapsService. Sem imagens e sem carga no banco. Retornos exigem conferência humana.";
        await File.WriteAllTextAsync(saida,documento.ToJsonString(options));
        Console.WriteLine($"Concluído. {consultas} links únicos consultados nesta execução; nenhum dado gravado no banco.");
    }
}
