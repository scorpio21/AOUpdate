using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class ReviewWriteApiTests
{
    [Fact] public void UrlGithubComentario() => Assert.Equal(
        "https://api.github.com/repos/scorpio21/AOUpdate/issues/3/comments",
        ReviewWriteApi.CrearUrl(false, "", "scorpio21/AOUpdate", 3, ReviewWriteApi.Accion.Comentario).AbsoluteUri);
    [Fact] public void UrlGithubAprobacion() => Assert.EndsWith("/pulls/3/reviews",
        ReviewWriteApi.CrearUrl(false, "", "scorpio21/AOUpdate", 3, ReviewWriteApi.Accion.Aprobar).AbsoluteUri);
    [Fact] public void UrlGitLabComentario() => Assert.Contains("grupo%2Fproyecto/merge_requests/9/notes",
        ReviewWriteApi.CrearUrl(true, "https://gitlab.com", "grupo/proyecto", 9, ReviewWriteApi.Accion.Comentario).AbsoluteUri);
    [Fact] public void UrlGitLabAprobar() => Assert.EndsWith("/merge_requests/9/approve",
        ReviewWriteApi.CrearUrl(true, "https://gitlab.com", "grupo/proyecto", 9, ReviewWriteApi.Accion.Aprobar).AbsoluteUri);
    [Fact] public void GitLabNoSolicitarCambios() => Assert.Throws<NotSupportedException>(() =>
        ReviewWriteApi.CrearUrl(true, "https://gitlab.com", "grupo/repo", 1, ReviewWriteApi.Accion.SolicitarCambios));
    [Fact] public void ComentarioRequiereTexto() => Assert.Throws<ArgumentException>(() =>
        ReviewWriteApi.CrearContenido(false, ReviewWriteApi.Accion.Comentario, " "));
    [Fact] public void SolicitarCambiosRequiereTexto() => Assert.Throws<ArgumentException>(() =>
        ReviewWriteApi.CrearContenido(false, ReviewWriteApi.Accion.SolicitarCambios, ""));
    [Fact] public void ComentarioLimitaTamano() => Assert.Throws<ArgumentException>(() =>
        ReviewWriteApi.CrearContenido(false, ReviewWriteApi.Accion.Comentario, new string('x',10001)));
    [Fact] public void AprobacionGitLabNoAdmiteTexto() => Assert.Throws<ArgumentException>(() =>
        ReviewWriteApi.CrearContenido(true, ReviewWriteApi.Accion.Aprobar, "texto"));
    [Fact] public void GithubAprobacionFormato() => Assert.Contains("\"APPROVE\"",
        ReviewWriteApi.CrearContenido(false, ReviewWriteApi.Accion.Aprobar, "OK"));
    [Fact] public void GithubSolicitarCambiosFormato() => Assert.Contains("REQUEST_CHANGES",
        ReviewWriteApi.CrearContenido(false, ReviewWriteApi.Accion.SolicitarCambios, "Revisar"));
    [Fact] public void GitLabComentarioFormato() => Assert.Contains("\"body\"",
        ReviewWriteApi.CrearContenido(true, ReviewWriteApi.Accion.Comentario, "Hola"));
    [Fact] public async Task TokenRequeridoNoHacePeticion()
    {
        var handler = new Handler(); using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<ArgumentException>(() => ReviewWriteApi.PublicarAsync(http,false,"","a/b",1,"",
            ReviewWriteApi.Accion.Comentario,"hola",CancellationToken.None));
        Assert.Equal(0,handler.Calls);
    }
    [Fact] public async Task PublicaUnaVezSinReintentos()
    {
        var handler = new Handler { Code = HttpStatusCode.ServiceUnavailable };
        using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<HttpRequestException>(() => ReviewWriteApi.PublicarAsync(http,false,"","a/b",1,"token",
            ReviewWriteApi.Accion.Comentario,"hola",CancellationToken.None));
        Assert.Equal(1,handler.Calls);
        Assert.Equal(HttpMethod.Post,handler.LastMethod);
    }
    [Fact] public async Task GithubEnvioCorrecto()
    {
        var handler = new Handler { Code = HttpStatusCode.Created };
        using var http = new HttpClient(handler);
        await ReviewWriteApi.PublicarAsync(http,false,"","a/b",1,"token",
            ReviewWriteApi.Accion.Comentario,"Hola",CancellationToken.None);
        Assert.Equal(1,handler.Calls);
        Assert.Equal("Bearer token",handler.Authorization);
        Assert.Contains("Hola",handler.Body);
    }
    [Fact] public async Task GitLabUsaTokenPrivado()
    {
        var handler = new Handler { Code = HttpStatusCode.Created };
        using var http = new HttpClient(handler);
        await ReviewWriteApi.PublicarAsync(http,true,"https://gitlab.com","a/b",1,"token",
            ReviewWriteApi.Accion.Comentario,"Hola",CancellationToken.None);
        Assert.Equal("token",handler.PrivateToken);
    }
    private sealed class Handler : HttpMessageHandler
    {
        public int Calls;
        public HttpStatusCode Code = HttpStatusCode.OK;
        public HttpMethod? LastMethod;
        public string Authorization = "", Body = "", PrivateToken = "";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Calls++;
            LastMethod = request.Method;
            Authorization = request.Headers.Authorization?.ToString() ?? "";
            if(request.Headers.TryGetValues("PRIVATE-TOKEN",out var values)) PrivateToken = string.Join("",values);
            Body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(ct);
            return new HttpResponseMessage(Code);
        }
    }
}
