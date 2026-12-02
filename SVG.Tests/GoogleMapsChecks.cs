using System.ComponentModel.DataAnnotations;
using System.Net;
using SVG.Infra.Services;

public static class GoogleMapsChecks
{
    public static async Task Run()
    {
        int checks=0;
        void Check(bool value,string text){if(!value)throw new Exception(text);checks++;}
        const string local="{\"id\":\"ChIJteste\",\"displayName\":{\"text\":\"Residencial Gran Paris\"},\"formattedAddress\":\"Endereço de teste\",\"location\":{\"latitude\":-16.1160155,\"longitude\":-47.9917886}}";
        var handler=new MapsHandler(request=>
        {
            if(request.RequestUri!.Host=="maps.app.goo.gl")
            {
                Check(!request.Headers.Contains("X-Goog-Api-Key"),"Chave vazou no redirecionamento.");
                var redirect=new HttpResponseMessage(HttpStatusCode.Redirect);
                redirect.Headers.Location=new Uri("https://www.google.com/maps/place/Residencial+Gran+Paris/");
                return redirect;
            }
            Check(request.RequestUri.Host=="places.googleapis.com","Destino inesperado.");
            Check(request.Headers.GetValues("X-Goog-Api-Key").Single()=="teste","Chave ausente.");
            Check(request.Headers.Contains("X-Goog-FieldMask"),"Field mask ausente.");
            return new(HttpStatusCode.OK){Content=new StringContent(request.Method==HttpMethod.Get?local:"{\"places\":["+local+"]}")};
        });
        using var client=new HttpClient(handler);
        var service=new GoogleMapsService(client,"teste");
        foreach(var link in new[]{
            "https://www.google.com/maps/place/Residencial+Gran+Paris/@-16.1184167,-47.9924444,877m/data=!3m1!1e3!4m12!1m5!3m4!2zabc!8m2!3d-16.1184167!4d-47.9924444!3m5!1s0x9359850024ffe207:0xed9083d22dc24160!8m2!3d-16.1160155!4d-47.9917886!16sabc?entry=ttu",
            "https://www.google.com/maps?q=-10,-20", "https://maps.app.goo.gl/exemplo"})
        {
            var resultado=await service.ResolverAsync(link);
            Check(resultado.Latitude==-16.1160155m && resultado.Longitude==-47.9917886m,"Coordenadas não vieram da API.");
            Check(resultado.RequerConfirmacao && resultado.PlaceId=="ChIJteste","Busca textual sem conferência.");
        }
        var detalhes=await service.ResolverAsync("https://www.google.com/maps/search/?query=local&query_place_id=ChIJteste");
        Check(!detalhes.RequerConfirmacao,"Place ID exato não reconhecido.");
        foreach(var link in new[]{"http://www.google.com/maps?q=1,2","https://google.com.evil.test/maps?q=1,2","https://127.0.0.1/maps?q=1,2","https://www.google.com:8443/maps?q=1,2","https://user@www.google.com/maps?q=1,2","https://www.google.com/maps/dir/A/B"})
        {
            var antes=handler.Calls;
            try{await service.ResolverAsync(link);throw new Exception("URL inválida aceita.");}
            catch(ValidationException){Check(handler.Calls==antes,"URL inválida gerou requisição.");}
        }
        foreach(var resposta in new[]{"{}","{\"places\":[{},{}]}","{\"places\":[{}]}","invalid"})
        {
            using var invalidClient=new HttpClient(new MapsHandler(_=>new(HttpStatusCode.OK){Content=new StringContent(resposta)}));
            try{await new GoogleMapsService(invalidClient,"teste").ResolverAsync("https://www.google.com/maps/place/Local/");throw new Exception("Resposta inválida aceita.");}
            catch(ValidationException){checks++;}
        }
        foreach(var status in new[]{HttpStatusCode.Forbidden,HttpStatusCode.TooManyRequests})
        {
            using var deniedClient=new HttpClient(new MapsHandler(_=>new(status)));
            try{await new GoogleMapsService(deniedClient,"teste").ResolverAsync("https://www.google.com/maps/place/Local/");throw new Exception("API recusada aceita.");}
            catch(ValidationException){checks++;}
        }
        using var badClient=new HttpClient(new MapsHandler(_=>{var r=new HttpResponseMessage(HttpStatusCode.Redirect);r.Headers.Location=new Uri("https://127.0.0.1/private");return r;}));
        try{await new GoogleMapsService(badClient,"teste").ResolverAsync("https://maps.app.goo.gl/exemplo");throw new Exception("Redirecionamento externo aceito.");}
        catch(ValidationException){checks++;}
        try{await new GoogleMapsService(client).ResolverAsync("https://www.google.com/maps/place/Local/");throw new Exception("Chave ausente aceita.");}
        catch(ValidationException ex){Check(ex.Message.Contains("ApiKey"),"Configuração ausente sem diagnóstico.");}
        Console.WriteLine($"Google Maps: {checks} verificações passaram (HTTP simulado).");
    }
    private sealed class MapsHandler(Func<HttpRequestMessage,HttpResponseMessage> response):HttpMessageHandler
    {
        public int Calls {get;private set;}
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {Calls++;return Task.FromResult(response(request));}
    }
}
