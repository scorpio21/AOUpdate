using AOUpdate.Core;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests;

public class JiraIssueAttachmentsTests
{
    const string Sitio = "https://demo.atlassian.net";
    const string Correo = "test@example.com";
    const string Token = "fake-token";
    const string Datos = """{"key":"AO-2","fields":{"attachment":[{"id":"15","filename":"captura.png","size":1024,"author":{"displayName":"Carmelo"}},{"id":"17","filename":"log.txt","size":0}]}}""";

    [Fact] public void UrlListado_UtilizaCamposAdjuntos() => Assert.Equal("https://demo.atlassian.net/rest/api/3/issue/AO-2?fields=attachment", JiraIssueAttachments.UrlListado(Sitio,"ao-2").AbsoluteUri);
    [Fact] public void UrlSubida_UtilizaEndpointDeAdjuntos() => Assert.EndsWith("/issue/AO-2/attachments", JiraIssueAttachments.UrlSubida(Sitio,"AO-2").AbsoluteUri);
    [Fact] public void UrlDescarga_UtilizaIdentificador() => Assert.EndsWith("/attachment/content/15", JiraIssueAttachments.UrlDescarga(Sitio,15).AbsoluteUri);
    [Fact] public void UrlDescarga_RechazaIdIncorrecto() => Assert.Throws<ArgumentException>(() => JiraIssueAttachments.UrlDescarga(Sitio,0));
    [Fact] public void Listado_ParsesArchivos() { var a=JiraIssueAttachments.ParsearListado(Datos,"AO-2"); Assert.Equal(2,a.Count); Assert.Equal("captura.png",a[0].Nombre); Assert.Equal(1024,a[0].Tamano); Assert.Equal("Carmelo",a[0].Autor); }
    [Fact] public void Listado_AutorOpcional() => Assert.Equal("", JiraIssueAttachments.ParsearListado(Datos,"AO-2")[1].Autor);
    [Fact] public void Listado_Vacio() => Assert.Empty(JiraIssueAttachments.ParsearListado("""{"key":"AO-2","fields":{"attachment":[]}}""","AO-2"));
    [Fact] public void Listado_OtraClaveRechazada() => Assert.Throws<FormatException>(()=>JiraIssueAttachments.ParsearListado(Datos,"AO-3"));
    [Fact] public void Listado_SinCampoRechazado() => Assert.Throws<FormatException>(()=>JiraIssueAttachments.ParsearListado("""{"key":"AO-2","fields":{}}""","AO-2"));
    [Fact] public void Listado_TamanoNegativoRechazado() => Assert.Throws<FormatException>(()=>JiraIssueAttachments.ParsearListado("""{"key":"AO-2","fields":{"attachment":[{"id":"1","filename":"a","size":-1}]}}""","AO-2"));

    [Fact] public async Task Listar_UsaBasicSinExponerToken()
    {
        var handler = new FakeHandler(req => { Assert.Equal(HttpMethod.Get,req.Method); Assert.Equal("Basic",req.Headers.Authorization?.Scheme); Assert.DoesNotContain(Token,req.RequestUri!.AbsoluteUri); return new HttpResponseMessage(HttpStatusCode.OK) { Content=new StringContent(Datos) }; });
        using var http = new HttpClient(handler);
        Assert.Equal(2,(await JiraIssueAttachments.ListarAsync(http,Sitio,"AO-2",Correo,Token)).Count);
    }

    [Fact] public async Task Subir_IncluyeCabeceraYMultipart()
    {
        var nombre = Path.GetTempFileName();
        await File.WriteAllTextAsync(nombre,"contenido");
        try
        {
            var handler = new FakeHandler(req => { Assert.Equal(HttpMethod.Post,req.Method); Assert.True(req.Headers.Contains("X-Atlassian-Token")); Assert.Equal("no-check",req.Headers.GetValues("X-Atlassian-Token").Single()); Assert.Equal("multipart/form-data",req.Content!.Headers.ContentType?.MediaType); return new HttpResponseMessage(HttpStatusCode.OK); });
            using var http = new HttpClient(handler);
            await JiraIssueAttachments.SubirAsync(http,Sitio,"AO-2",Correo,Token,nombre);
        }
        finally { File.Delete(nombre); }
    }

    [Fact] public async Task Subir_RechazaArchivoVacio()
    {
        var nombre = Path.GetTempFileName();
        try { using var http=new HttpClient(new FakeHandler(_=>throw new Exception("no debe consultar"))); await Assert.ThrowsAsync<ArgumentException>(()=>JiraIssueAttachments.SubirAsync(http,Sitio,"AO-2",Correo,Token,nombre)); }
        finally { File.Delete(nombre); }
    }

    [Fact] public async Task Descargar_ProtegeArchivoExistente()
    {
        var nombre=Path.GetTempFileName();
        try { using var http = new HttpClient(new FakeHandler(_=>throw new Exception("no debe consultar"))); await Assert.ThrowsAsync<IOException>(()=>JiraIssueAttachments.DescargarAsync(http,Sitio,1,Correo,Token,nombre)); }
        finally { File.Delete(nombre); }
    }

    [Fact] public async Task Descargar_AlmacenaContenido()
    {
        var nombre=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".txt");
        try
        {
            using var http = new HttpClient(new FakeHandler(_=>new HttpResponseMessage(HttpStatusCode.OK) { Content=new ByteArrayContent(Encoding.UTF8.GetBytes("archivo")) }));
            await JiraIssueAttachments.DescargarAsync(http,Sitio,1,Correo,Token,nombre);
            Assert.Equal("archivo",await File.ReadAllTextAsync(nombre));
        }
        finally { if (File.Exists(nombre)) File.Delete(nombre); }
    }

    [Fact] public async Task Listar_ErrorPermisos()
    {
        using var http = new HttpClient(new FakeHandler(_=>new HttpResponseMessage(HttpStatusCode.Forbidden)));
        var ex=await Assert.ThrowsAsync<HttpRequestException>(()=>JiraIssueAttachments.ListarAsync(http,Sitio,"AO-2",Correo,Token));
        Assert.Contains("403",ex.Message);
    }

    [Fact] public void UrlEliminacion_UsaEndpointCorrecto() =>
        Assert.Equal("https://demo.atlassian.net/rest/api/3/attachment/15", JiraIssueAttachments.UrlEliminacion(Sitio, 15).AbsoluteUri);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UrlEliminacion_RechazaIdentificadorInvalido(long id) =>
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.UrlEliminacion(Sitio, id));

    [Fact] public async Task Eliminar_UsaDeleteYAutenticacionBasic()
    {
        var handler = new FakeHandler(req =>
        {
            Assert.Equal(HttpMethod.Delete, req.Method);
            Assert.Equal("/rest/api/3/attachment/15", req.RequestUri!.AbsolutePath);
            Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
            Assert.DoesNotContain(Token, req.RequestUri.AbsoluteUri);
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });
        using var http = new HttpClient(handler);
        await JiraIssueAttachments.EliminarAsync(http, Sitio, 15, Correo, Token);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "401")]
    [InlineData(HttpStatusCode.Forbidden, "403")]
    [InlineData(HttpStatusCode.NotFound, "404")]
    [InlineData((HttpStatusCode)429, "429")]
    public async Task Eliminar_ExplicaErroresHttp(HttpStatusCode codigo, string texto)
    {
        using var http = new HttpClient(new FakeHandler(_ => new HttpResponseMessage(codigo)));
        var ex = await Assert.ThrowsAsync<HttpRequestException>(() =>
            JiraIssueAttachments.EliminarAsync(http, Sitio, 15, Correo, Token));
        Assert.Contains(texto, ex.Message);
    }

    [Fact] public async Task Eliminar_NoHacePeticionConIdInvalido()
    {
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No se debe consultar Jira")));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            JiraIssueAttachments.EliminarAsync(http, Sitio, 0, Correo, Token));
    }

    [Fact] public async Task Eliminar_RespetaCancelacion()
    {
        using var ct = new CancellationTokenSource(); ct.Cancel();
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No se debe consultar Jira")));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            JiraIssueAttachments.EliminarAsync(http, Sitio, 15, Correo, Token, ct.Token));
    }

    sealed class FakeHandler(Func<HttpRequestMessage,HttpResponseMessage> fn) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(fn(request));
    }
}
