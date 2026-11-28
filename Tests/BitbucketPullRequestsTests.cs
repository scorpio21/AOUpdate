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
}
