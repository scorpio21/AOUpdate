using System.Net;
using System.Net.Http;
using System.Text;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class BitbucketPullRequestsTests
{
    private static readonly BitbucketCredentialStore.Datos Cloud = new(true,"","a@b.com","token-prueba");
    private static readonly BitbucketCredentialStore.Datos Server = new(false,"https://git.example.com/bb","","token-prueba");
    private sealed class Handler(Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken) => responder(request,cancellationToken);
    }
    private static HttpResponseMessage Json(string cuerpo, HttpStatusCode estado = HttpStatusCode.OK) => new(estado) { Content = new StringContent(cuerpo,Encoding.UTF8,"application/json") };
    [Fact]
    public async Task CloudLeeDetalles()
    {
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal(HttpMethod.Get,req.Method);
            Assert.Equal("Basic",req.Headers.Authorization!.Scheme);
            Assert.Equal("/2.0/repositories/aoupdate/demo/pullrequests",req.RequestUri!.AbsolutePath);
            Assert.Contains("state=OPEN",req.RequestUri.Query);
            return Task.FromResult(Json("""{"values":[{"id":1,"title":"Cambio","state":"OPEN","description":"Detalle","source":{"branch":{"name":"feature"}},"destination":{"branch":{"name":"main"}},"author":{"display_name":"Autor"}}]}"""));
        }));
        var pr = Assert.Single(await new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","OPEN",default));
        Assert.Equal(new BitbucketRepos.PullRequest(1,"Cambio","OPEN","feature","main","Autor","Detalle"),pr);
    }
    [Theory]
    [InlineData("OPEN")]
    [InlineData("MERGED")]
    [InlineData("DECLINED")]
    public async Task CloudRespetaLimiteDePaginaPullRequests(string estado)
    {
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal("?pagelen=50&state=" + estado, req.RequestUri!.Query);
            return Task.FromResult(Json("""{"values":[]}"""));
        }));
        Assert.Empty(await new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo",estado,default));
    }
    [Fact]
    public async Task ServerConContextoYDetalles()
    {
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal("Bearer",req.Headers.Authorization!.Scheme);
            Assert.Equal("/bb/rest/api/1.0/projects/PROJ/repos/demo/pull-requests",req.RequestUri!.AbsolutePath);
            Assert.Contains("state=MERGED",req.RequestUri.Query);
            return Task.FromResult(Json("""{"values":[{"id":2,"title":"Cambio","state":"MERGED","fromRef":{"displayId":"feature"},"toRef":{"displayId":"main"},"author":{"user":{"displayName":"Autor"}}}],"isLastPage":true}"""));
        }));
        var pr = Assert.Single(await new BitbucketRepos(http,Server).PullRequestsAsync("PROJ","demo","MERGED",default));
        Assert.Equal(new BitbucketRepos.PullRequest(2,"Cambio","MERGED","feature","main","Autor",""),pr);
    }
    [Fact]
    public async Task CloudPagina()
    {
        int llamadas=0;
        using var http = new HttpClient(new Handler((req,ct) => {
            llamadas++;
            return Task.FromResult(Json(llamadas == 1 ? """{"values":[{"id":1}],"next":"https://api.bitbucket.org/2.0/repositories/aoupdate/demo/pullrequests?page=2&state=DECLINED"}""" : """{"values":[{"id":2}]}"""));
        }));
        Assert.Equal(new[]{1,2},(await new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","DECLINED",default)).Select(p=>p.Id));
        Assert.Equal(2,llamadas);
    }
    [Fact]
    public async Task ServerConservaEstadoAlPaginar()
    {
        int llamadas=0;
        using var http = new HttpClient(new Handler((req,ct) => {
            llamadas++;
            Assert.Contains("state=DECLINED",req.RequestUri!.Query);
            if(llamadas==2) Assert.Contains("start=25",req.RequestUri.Query);
            return Task.FromResult(Json(llamadas==1 ? """{"values":[{"id":1}],"isLastPage":false,"nextPageStart":25}""" : """{"values":[{"id":2}],"isLastPage":true}"""));
        }));
        Assert.Equal(2,(await new BitbucketRepos(http,Server).PullRequestsAsync("PROJ","demo","DECLINED",default)).Count);
        Assert.Equal(2,llamadas);
    }
    [Fact]
    public async Task RechazaEstadoInvalido()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<ArgumentException>(()=>new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","OPEN&state=MERGED",default));
    }
    [Fact]
    public async Task RechazaPaginaExterna()
    {
        int llamadas=0;
        using var http = new HttpClient(new Handler((_,_)=> { llamadas++; return Task.FromResult(Json("""{"values":[],"next":"https://otro.example/2.0/pullrequests"}""")); }));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","OPEN",default));
        Assert.Equal(1,llamadas);
    }
    [Fact]
    public async Task CancelacionAntesDeEnviar()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","OPEN",cts.Token));
    }
    [Fact]
    public async Task ErrorOcultaToken()
    {
        using var http = new HttpClient(new Handler((_,_)=>Task.FromResult(Json("""{"error":{"message":"Acceso denegado token-prueba"}}""",HttpStatusCode.Forbidden))));
        var ex=await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Cloud).PullRequestsAsync("aoupdate","demo","OPEN",default));
        Assert.Contains("403",ex.Message); Assert.DoesNotContain("token-prueba",ex.Message);
    }
    [Fact]
    public async Task CloudCreaPullRequestEnRamasIndicadas()
    {
        using var http = new HttpClient(new Handler(async (req,ct) => {
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("/2.0/repositories/aoupdate/demo/pullrequests", req.RequestUri!.AbsolutePath);
            using var json = System.Text.Json.JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            var root = json.RootElement;
            Assert.Equal("Cambio", root.GetProperty("title").GetString());
            Assert.Equal("feature/test", root.GetProperty("source").GetProperty("branch").GetProperty("name").GetString());
            Assert.Equal("main", root.GetProperty("destination").GetProperty("branch").GetProperty("name").GetString());
            Assert.False(root.GetProperty("close_source_branch").GetBoolean());
            return Json("{}", HttpStatusCode.Created);
        }));
        await new BitbucketRepos(http,Cloud).CrearPullRequestAsync("aoupdate","demo","Cambio","feature/test","main",default);
    }
    [Theory]
    [InlineData(true,"merge")]
    [InlineData(false,"decline")]
    public async Task CloudCambiaPullRequest(bool fusionar,string ruta)
    {
        using var http = new HttpClient(new Handler(async (req,ct) => {
            Assert.Equal(HttpMethod.Post,req.Method);
            Assert.Equal("/2.0/repositories/aoupdate/demo/pullrequests/7/"+ruta,req.RequestUri!.AbsolutePath);
            if (fusionar) {
                using var json = System.Text.Json.JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
                Assert.False(json.RootElement.GetProperty("close_source_branch").GetBoolean());
            }
            return Json("{}");
        }));
        await new BitbucketRepos(http,Cloud).CambiarPullRequestAsync("aoupdate","demo",7,fusionar,default);
    }
    [Fact]
    public async Task CloudRechazaRamasIguales()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<ArgumentException>(()=>new BitbucketRepos(http,Cloud).CrearPullRequestAsync("aoupdate","demo","Cambio","main","main",default));
    }
    [Fact]
    public async Task CloudRechazaIdInvalido()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<ArgumentException>(()=>new BitbucketRepos(http,Cloud).CambiarPullRequestAsync("aoupdate","demo",0,true,default));
    }
    [Fact]
    public async Task ServerCreaPullRequest()
    {
        using var http = new HttpClient(new Handler(async (req,ct) => {
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("Bearer", req.Headers.Authorization!.Scheme);
            Assert.Equal("/bb/rest/api/1.0/projects/PROJ/repos/demo/pull-requests", req.RequestUri!.AbsolutePath);
            using var json = System.Text.Json.JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            var root = json.RootElement;
            Assert.Equal("Cambio", root.GetProperty("title").GetString());
            foreach (var (campo, rama) in new[] { ("fromRef", "feature/test"), ("toRef", "main") }) {
                var referencia = root.GetProperty(campo);
                Assert.Equal("refs/heads/" + rama, referencia.GetProperty("id").GetString());
                Assert.Equal("demo", referencia.GetProperty("repository").GetProperty("slug").GetString());
                Assert.Equal("PROJ", referencia.GetProperty("repository").GetProperty("project").GetProperty("key").GetString());
            }
            return Json("", HttpStatusCode.Created);
        }));
        var api = new BitbucketRepos(http,Server);
        Assert.True(api.PermiteEscrituraPullRequests);
        await api.CrearPullRequestAsync("PROJ","demo","Cambio","feature/test","main",default);
    }
    [Theory]
    [InlineData(true,"merge")]
    [InlineData(false,"decline")]
    public async Task ServerCambiaPullRequestConVersion(bool fusionar, string accion)
    {
        using var http = new HttpClient(new Handler(async (req,ct) => {
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("/bb/rest/api/1.0/projects/PROJ/repos/demo/pull-requests/7/" + accion, req.RequestUri!.AbsolutePath);
            Assert.Equal("?version=0", req.RequestUri.Query);
            using var json = System.Text.Json.JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            Assert.Equal(0, json.RootElement.GetProperty("version").GetInt32());
            return Json("", HttpStatusCode.NoContent);
        }));
        await new BitbucketRepos(http,Server).CambiarPullRequestAsync("PROJ","demo",7,fusionar,default,0);
    }
    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    public async Task ServerBloqueaVersionInvalida(int? version)
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<ArgumentException>(()=>new BitbucketRepos(http,Server).CambiarPullRequestAsync("PROJ","demo",7,true,default,version));
    }
    [Fact]
    public async Task ServerRamasPaginadas()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal("/bb/rest/api/1.0/projects/PROJ/repos/demo/branches",req.RequestUri!.AbsolutePath);
            llamadas++;
            if (llamadas == 2) Assert.Contains("start=12",req.RequestUri.Query);
            return Task.FromResult(Json(llamadas == 1 ? """{"values":[{"displayId":"main"}],"isLastPage":false,"nextPageStart":12}""" : """{"values":[{"displayId":"main"},{"displayId":"feature/test"}],"isLastPage":true}"""));
        }));
        Assert.Equal(new[]{"feature/test","main"},await new BitbucketRepos(http,Server).RamasAsync("PROJ","demo",default));
        Assert.Equal(2,llamadas);
    }
    [Fact]
    public async Task ServerLeeVersionYBloqueaAccionesSinElla()
    {
        using var http = new HttpClient(new Handler((_,_)=>Task.FromResult(Json("""{"values":[{"id":1,"state":"OPEN","version":0},{"id":2,"state":"OPEN"},{"id":3,"state":"MERGED","version":4}],"isLastPage":true}"""))));
        var api = new BitbucketRepos(http,Server);
        var prs = await api.PullRequestsAsync("PROJ","demo","OPEN",default);
        Assert.Equal(0,prs[0].Version);
        Assert.True(api.PuedeCambiarPullRequest(prs[0]));
        Assert.False(api.PuedeCambiarPullRequest(prs[1]));
        Assert.False(api.PuedeCambiarPullRequest(prs[2]));
    }
    [Fact]
    public async Task ServerConflictoNoReintenta()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((_,_)=> {
            llamadas++;
            return Task.FromResult(Json("""{"errors":[{"message":"Version mismatch"}]}""",HttpStatusCode.Conflict));
        }));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Server).CambiarPullRequestAsync("PROJ","demo",7,true,default,1));
        Assert.Contains("versión desactualizada",BitbucketRepos.ErrorPullRequest(ex.Message));
        Assert.Equal(1,llamadas);
    }
    [Fact]
    public async Task CloudRamasPaginadasOrdenadasSinDuplicados()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Equal("/2.0/repositories/aoupdate/demo/refs/branches", req.RequestUri!.AbsolutePath);
            llamadas++;
            if (llamadas == 1) Assert.Equal("?pagelen=50", req.RequestUri.Query);
            return Task.FromResult(Json(llamadas == 1 ? """{"values":[{"name":"main"},{"name":"feature/test"}],"next":"https://api.bitbucket.org/2.0/repositories/aoupdate/demo/refs/branches?page=2"}""" : """{"values":[{"name":"main"},{"name":"dev"},{}]}"""));
        }));
        Assert.Equal(new[]{"dev","feature/test","main"}, await new BitbucketRepos(http,Cloud).RamasCloudAsync("aoupdate","demo",default));
        Assert.Equal(2,llamadas);
    }
    [Fact]
    public async Task CloudRamasRechazaPaginaExterna()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((_,_) => { llamadas++; return Task.FromResult(Json("""{"values":[],"next":"https://otro.example/branches"}""")); }));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Cloud).RamasCloudAsync("aoupdate","demo",default));
        Assert.Equal(1,llamadas);
    }
    [Fact]
    public async Task ServerNoConsultaRamasCloud()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<NotSupportedException>(()=>new BitbucketRepos(http,Server).RamasCloudAsync("PROJ","demo",default));
    }
    [Theory]
    [InlineData("Bitbucket HTTP 400 (POST /merge). You can't merge until you resolve all merge conflicts.", "conflictos")]
    [InlineData("Bitbucket HTTP 401 (GET /).", "credenciales")]
    [InlineData("Bitbucket HTTP 403 (GET /).", "permisos")]
    [InlineData("Bitbucket HTTP 404 (GET /).", "no encontrado")]
    [InlineData("Bitbucket HTTP 429 (GET /).", "límite")]
    [InlineData("Bitbucket HTTP 500 (GET /).", "HTTP 500")]
    public void ErrorPullRequestExplicaEnEspanol(string entrada, string esperado)
    {
        Assert.Contains(esperado, BitbucketRepos.ErrorPullRequest(entrada));
    }
    [Theory]
    [InlineData(201, "respuesta no JSON")]
    [InlineData(202, "")]
    [InlineData(204, "")]
    public async Task CloudCreacionAceptadaNoDependeDelCuerpo(int estado, string cuerpo)
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((_, _) => {
            llamadas++;
            return Task.FromResult(Json(cuerpo, (HttpStatusCode)estado));
        }));
        await new BitbucketRepos(http, Cloud).CrearPullRequestAsync("aoupdate", "demo", "Cambio", "feature", "main", default);
        Assert.Equal(1, llamadas);
    }
    [Fact]
    public async Task CloudFusionAceptadaNoDependeDelCuerpo()
    {
        using var http = new HttpClient(new Handler((_, _) => Task.FromResult(Json("respuesta no JSON", HttpStatusCode.Accepted))));
        await new BitbucketRepos(http, Cloud).CambiarPullRequestAsync("aoupdate", "demo", 1, true, default);
    }
    [Fact]
    public async Task CloudEscrituraMantieneErrorHttp()
    {
        using var http = new HttpClient(new Handler((_, _) => Task.FromResult(Json("""{"error":{"message":"resolve all merge conflicts"}}""", HttpStatusCode.BadRequest))));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => new BitbucketRepos(http, Cloud).CambiarPullRequestAsync("aoupdate", "demo", 1, true, default));
        Assert.Contains("conflictos", BitbucketRepos.ErrorPullRequest(ex.Message));
    }
    [Theory]
    [InlineData("", true, "main")]
    [InlineData("feature", true, "feature")]
    [InlineData("borrada", true, "main")]
    [InlineData("", false, "")]
    [InlineData("feature", false, "feature")]
    public void SeleccionRamaRespetaEleccionYDestinoMain(string anterior, bool destino, string esperado)
    {
        Assert.Equal(esperado, BitbucketRepos.RamaSeleccionada(new[] { "feature", "main" }, anterior, destino));
    }
    [Fact]
    public void SinMainNoEligeDestinoArbitrario()
    {
        Assert.Equal("", BitbucketRepos.RamaSeleccionada(new[] { "master", "feature" }, "", true));
    }
}
