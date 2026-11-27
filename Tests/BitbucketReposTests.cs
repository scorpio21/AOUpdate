using System.Net;
using System.Net.Http;
using System.Text;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class BitbucketReposTests
{
    private static readonly BitbucketCredentialStore.Datos Cloud = new(true,"","a@b.com","token-prueba");
    private static readonly BitbucketCredentialStore.Datos Server = new(false,"https://git.example.com/bb","","token-prueba");
    private sealed class Handler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => responder(request,cancellationToken);
    }
    private static HttpResponseMessage Json(string cuerpo) => new(HttpStatusCode.OK) { Content = new StringContent(cuerpo,Encoding.UTF8,"application/json") };
    [Fact]
    public async Task GruposCloudPaginados()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((req,ct) => {
            Assert.Equal("Basic",req.Headers.Authorization!.Scheme);
            llamadas++;
            Assert.Equal("/2.0/user/workspaces", req.RequestUri!.AbsolutePath);
            Assert.Equal(llamadas == 1 ? "?pagelen=100" : "?page=2", req.RequestUri.Query);
            return Task.FromResult(Json(llamadas == 1 ? "{\"values\":[{\"administrator\":true,\"workspace\":{\"slug\":\"uno\",\"name\":\"Uno\"}}],\"next\":\"https://api.bitbucket.org/2.0/user/workspaces?page=2\"}" : "{\"values\":[{\"administrator\":false,\"workspace\":{\"slug\":\"dos\"}}]}"));
        }));
        var grupos = await new BitbucketRepos(http,Cloud).GruposAsync(default);
        Assert.Equal(new[]{"uno","dos"},grupos.Select(g=>g.Id));
        Assert.Equal(new[]{"Uno","dos"},grupos.Select(g=>g.Nombre));
        Assert.Equal(2,llamadas);
    }
    [Fact]
    public async Task RechazaPaginacionExterna()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Handler((req,ct) => { llamadas++; return Task.FromResult(Json("{\"values\":[],\"next\":\"https://otro.example/2.0/user/workspaces\"}")); }));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Cloud).GruposAsync(default));
        Assert.Equal(1,llamadas);
    }
    [Fact]
    public async Task ServerPaginadoConContexto()
    {
        int llamadas=0;
        using var http = new HttpClient(new Handler((req,ct)=>{
            Assert.Equal("Bearer",req.Headers.Authorization!.Scheme);
            Assert.StartsWith("https://git.example.com/bb/rest/api/1.0/projects/PRJ/repos?limit=100",req.RequestUri!.AbsoluteUri);
            llamadas++;
            if(llamadas==2) Assert.Contains("start=25",req.RequestUri.Query);
            return Task.FromResult(Json(llamadas==1 ? "{\"values\":[{\"name\":\"A\",\"slug\":\"a\",\"public\":false}],\"isLastPage\":false,\"nextPageStart\":25}" : "{\"values\":[{\"name\":\"B\",\"slug\":\"b\",\"public\":true}],\"isLastPage\":true}"));
        }));
        var repos=await new BitbucketRepos(http,Server).ListarAsync("PRJ",default);
        Assert.Equal(new[]{"Privado","Público"},repos.Select(r=>r.Visibilidad));
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task CrearCloudRespetaPrivacidad(bool privado)
    {
        using var http = new HttpClient(new Handler(async (req,ct)=>{
            Assert.Equal(HttpMethod.Post,req.Method);
            Assert.Equal("https://api.bitbucket.org/2.0/repositories/mi-grupo/demo",req.RequestUri!.AbsoluteUri);
            using var j=System.Text.Json.JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            Assert.Equal(privado,j.RootElement.GetProperty("is_private").GetBoolean());
            Assert.Equal("PROJ",j.RootElement.GetProperty("project").GetProperty("key").GetString());
            return Json("{\"name\":\"Demo\",\"slug\":\"demo\",\"is_private\":"+(privado?"true":"false")+"}");
        }));
        Assert.Equal(privado?"Privado":"Público",(await new BitbucketRepos(http,Cloud).CrearAsync("mi-grupo","Demo",privado,default,"PROJ")).Visibilidad);
    }
    [Theory]
    [InlineData("https://usuario:secreto@bitbucket.org/a/b.git","https://bitbucket.org/a/b.git")]
    [InlineData("http://bitbucket.org/a/b.git","")]
    [InlineData("https://bitbucket.org/a/b.git?token=secreto","")]
    public void UrlNoCopiaCredenciales(string entrada,string salida) => Assert.Equal(salida,BitbucketRepos.UrlSegura(entrada));
    [Fact]
    public async Task Cancelacion()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>new BitbucketRepos(http,Cloud).GruposAsync(cts.Token));
    }
    [Fact]
    public async Task ProyectosCloud()
    {
        using var http = new HttpClient(new Handler((req,ct)=>{
            Assert.Equal("/2.0/workspaces/aoupdate/projects",req.RequestUri!.AbsolutePath);
            return Task.FromResult(Json("{\"values\":[{\"key\":\"PROJ\",\"name\":\"Untitled project\"}]}"));
        }));
        Assert.Equal("PROJ",Assert.Single(await new BitbucketRepos(http,Cloud).ProyectosAsync("aoupdate",default)).Id);
    }
    [Fact]
    public async Task CrearCloudSinProyectoRechazado()
    {
        using var http = new HttpClient(new Handler((_,_)=>throw new Exception("No debe enviar")));
        await Assert.ThrowsAsync<ArgumentException>(()=>new BitbucketRepos(http,Cloud).CrearAsync("aoupdate","demo",true,default));
    }
    [Fact]
    public async Task ErrorCloudOcultaToken()
    {
        using var http = new HttpClient(new Handler((_,_)=>Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent("{\"error\":{\"message\":\"Proyecto inválido token-prueba\"}}") })));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(()=>new BitbucketRepos(http,Cloud).CrearAsync("aoupdate","demo",true,default,"PROJ"));
        Assert.Contains("Proyecto inválido",ex.Message);
        Assert.DoesNotContain("token-prueba",ex.Message);
    }
}
