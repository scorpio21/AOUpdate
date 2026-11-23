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

    [Fact]
    public void Lote_RechazaSeleccionVacia() =>
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.ValidarLote(Array.Empty<string>()));

    [Fact]
    public void Lote_RechazaDemasiadosArchivos() =>
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.ValidarLote(
            Enumerable.Repeat("archivo.txt", JiraIssueAttachments.MaximoArchivosPorLote + 1).ToArray()));

    [Fact]
    public void Lote_RechazaArchivoNoExistente() =>
        Assert.Throws<FileNotFoundException>(() => JiraIssueAttachments.ValidarLote(
            new[] { Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")) }));

    [Fact]
    public void Lote_RechazaArchivoVacio()
    {
        string ruta = Path.GetTempFileName();
        try { Assert.Throws<ArgumentException>(() => JiraIssueAttachments.ValidarLote(new[] { ruta })); }
        finally { File.Delete(ruta); }
    }

    [Fact]
    public void Lote_RechazaDuplicados()
    {
        string ruta = Path.GetTempFileName();
        try
        {
            File.WriteAllText(ruta, "contenido");
            Assert.Throws<ArgumentException>(() => JiraIssueAttachments.ValidarLote(new[] { ruta, ruta }));
        }
        finally { File.Delete(ruta); }
    }

    [Fact]
    public async Task Lote_SubeArchivosEnOrdenEInformaProgreso()
    {
        string uno = Path.GetTempFileName();
        string dos = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(uno, "primero");
            await File.WriteAllTextAsync(dos, "segundo");
            int peticiones = 0;
            var avances = new System.Collections.Generic.List<(int, int, string)>();
            using var http = new HttpClient(new FakeHandler(req =>
            {
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
                Assert.True(req.Headers.Contains("X-Atlassian-Token"));
                peticiones++;
                return new HttpResponseMessage(HttpStatusCode.OK);
            }));
            int completados = await JiraIssueAttachments.SubirLoteAsync(
                http, Sitio, "AO-2", Correo, Token, new[] { uno, dos },
                (actual, total, nombre) => avances.Add((actual, total, nombre)));
            Assert.Equal(2, completados);
            Assert.Equal(2, peticiones);
            Assert.Equal(new[] { (1, 2, Path.GetFileName(uno)), (2, 2, Path.GetFileName(dos)) }, avances);
        }
        finally { File.Delete(uno); File.Delete(dos); }
    }

    [Fact]
    public async Task Lote_ValidaTodoAntesDeEnviar()
    {
        string ruta = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(ruta, "válido");
            using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe enviar peticiones")));
            await Assert.ThrowsAsync<FileNotFoundException>(() => JiraIssueAttachments.SubirLoteAsync(
                http, Sitio, "AO-2", Correo, Token,
                new[] { ruta, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")) }));
        }
        finally { File.Delete(ruta); }
    }

    [Fact]
    public async Task Lote_FalloSegundoArchivoExplicaParcialidad()
    {
        string uno = Path.GetTempFileName();
        string dos = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(uno, "primero");
            await File.WriteAllTextAsync(dos, "segundo");
            int peticiones = 0;
            using var http = new HttpClient(new FakeHandler(_ =>
                ++peticiones == 1 ? new HttpResponseMessage(HttpStatusCode.OK)
                    : new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<IOException>(() => JiraIssueAttachments.SubirLoteAsync(
                http, Sitio, "AO-2", Correo, Token, new[] { uno, dos }));
            Assert.Equal(2, peticiones);
            Assert.Contains("1 de 2", ex.Message);
            Assert.Contains(Path.GetFileName(dos), ex.Message);
        }
        finally { File.Delete(uno); File.Delete(dos); }
    }

    [Fact]
    public async Task Lote_CanceladoNoEnviaPeticiones()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe consultar Jira")));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => JiraIssueAttachments.SubirLoteAsync(
            http, Sitio, "AO-2", Correo, Token, Array.Empty<string>(), ct: cts.Token));
    }

    [Fact]
    public void DescargaLote_RechazaSeleccionVacia()
    {
        string carpeta = Path.GetTempPath();
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararDescargaLote(
            Array.Empty<JiraIssueAttachments.Adjunto>(), carpeta));
    }

    [Fact]
    public void DescargaLote_RechazaCarpetaInexistente() =>
        Assert.Throws<DirectoryNotFoundException>(() => JiraIssueAttachments.PrepararDescargaLote(
            new[] { new JiraIssueAttachments.Adjunto(1, "a.txt", 1, "yo") },
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))));

    [Theory]
    [InlineData("../malicioso.txt")]
    [InlineData("carpeta/archivo.txt")]
    [InlineData("carpeta\\archivo.txt")]
    [InlineData("..")]
    public void DescargaLote_RechazaNombreInseguro(string nombre) =>
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararDescargaLote(
            new[] { new JiraIssueAttachments.Adjunto(1, nombre, 1, "yo") }, Path.GetTempPath()));

    [Fact]
    public void DescargaLote_RechazaNombresRepetidosSinDistinguirMayusculas() =>
        Assert.Throws<IOException>(() => JiraIssueAttachments.PrepararDescargaLote(
            new[] { new JiraIssueAttachments.Adjunto(1, "Foto.png", 1, "yo"),
                    new JiraIssueAttachments.Adjunto(2, "foto.PNG", 1, "yo") }, Path.GetTempPath()));

    [Fact]
    public void DescargaLote_RechazaIdsDuplicados() =>
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararDescargaLote(
            new[] { new JiraIssueAttachments.Adjunto(1, "uno.txt", 1, "yo"),
                    new JiraIssueAttachments.Adjunto(1, "dos.txt", 1, "yo") }, Path.GetTempPath()));

    [Fact]
    public void DescargaLote_RechazaDestinoExistente()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            File.WriteAllText(Path.Combine(carpeta, "fichero.txt"), "original");
            Assert.Throws<IOException>(() => JiraIssueAttachments.PrepararDescargaLote(
                new[] { new JiraIssueAttachments.Adjunto(1, "fichero.txt", 1, "yo") }, carpeta));
            Assert.Equal("original", File.ReadAllText(Path.Combine(carpeta, "fichero.txt")));
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public async Task DescargaLote_DescargaSecuencialYNotificaProgreso()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            var adjuntos = new[] { new JiraIssueAttachments.Adjunto(10, "uno.txt", 4, "yo"),
                                   new JiraIssueAttachments.Adjunto(20, "dos.txt", 3, "yo") };
            var peticiones = new System.Collections.Generic.List<string>();
            var progreso = new System.Collections.Generic.List<(int, int, string)>();
            using var http = new HttpClient(new FakeHandler(req =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
                peticiones.Add(req.RequestUri!.AbsolutePath);
                return new HttpResponseMessage(HttpStatusCode.OK)
                { Content = new StringContent(peticiones.Count == 1 ? "uno!" : "dos") };
            }));
            int completados = await JiraIssueAttachments.DescargarLoteAsync(http, Sitio,
                Correo, Token, adjuntos, carpeta,
                (actual, total, nombre) => progreso.Add((actual, total, nombre)));
            Assert.Equal(2, completados);
            Assert.Equal(new[] { "/rest/api/3/attachment/content/10", "/rest/api/3/attachment/content/20" }, peticiones);
            Assert.Equal("uno!", File.ReadAllText(Path.Combine(carpeta, "uno.txt")));
            Assert.Equal("dos", File.ReadAllText(Path.Combine(carpeta, "dos.txt")));
            Assert.Equal(new[] { (1, 2, "uno.txt"), (2, 2, "dos.txt") }, progreso);
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public async Task DescargaLote_ValidaTodosLosDestinosAntesDePedir()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            File.WriteAllText(Path.Combine(carpeta, "dos.txt"), "protegido");
            using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe consultar Jira")));
            await Assert.ThrowsAsync<IOException>(() => JiraIssueAttachments.DescargarLoteAsync(http,
                Sitio, Correo, Token, new[] { new JiraIssueAttachments.Adjunto(1,"uno.txt", 1,""),
                new JiraIssueAttachments.Adjunto(2,"dos.txt",1,"") }, carpeta));
            Assert.False(File.Exists(Path.Combine(carpeta, "uno.txt")));
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public async Task DescargaLote_ErrorSegundoInformaArchivosDescargados()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            int peticiones = 0;
            using var http = new HttpClient(new FakeHandler(_ =>
                ++peticiones == 1
                  ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("bien") }
                  : new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<IOException>(() => JiraIssueAttachments.DescargarLoteAsync(
                http, Sitio, Correo, Token,
                new[] { new JiraIssueAttachments.Adjunto(1,"uno.txt",1,""),
                        new JiraIssueAttachments.Adjunto(2,"dos.txt",1,"") }, carpeta));
            Assert.Contains("1 de 2", ex.Message);
            Assert.True(File.Exists(Path.Combine(carpeta, "uno.txt")));
            Assert.False(File.Exists(Path.Combine(carpeta, "dos.txt")));
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public async Task DescargaLote_CanceladoNoHacePeticiones()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe consultar Jira")));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => JiraIssueAttachments.DescargarLoteAsync(
            http, Sitio, Correo, Token, Array.Empty<JiraIssueAttachments.Adjunto>(), Path.GetTempPath(), ct: cts.Token));
    }

    [Fact]
    public void EliminacionLote_RechazaVacioYUnico()
    {
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(Array.Empty<JiraIssueAttachments.Adjunto>()));
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(new[] { new JiraIssueAttachments.Adjunto(1, "a.txt", 1, "") }));
    }

    [Fact]
    public void EliminacionLote_RechazaDemasiados()
    {
        var seleccion = Enumerable.Range(1, JiraIssueAttachments.MaximoArchivosPorLote + 1)
            .Select(i => new JiraIssueAttachments.Adjunto(i, $"{i}.txt", 1, "")).ToArray();
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(seleccion));
    }

    [Fact]
    public void EliminacionLote_RechazaIdsDuplicados()
    {
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(3, "a.txt", 1, ""), new JiraIssueAttachments.Adjunto(3, "b.txt", 1, "") };
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(seleccion));
    }

    [Fact]
    public void EliminacionLote_RechazaIdsInvalidos()
    {
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(1, "a.txt", 1, ""), new JiraIssueAttachments.Adjunto(0, "b.txt", 1, "") };
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(seleccion));
    }

    [Fact]
    public void EliminacionLote_RechazaNombreVacio()
    {
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(1, "a.txt", 1, ""), new JiraIssueAttachments.Adjunto(2, "  ", 1, "") };
        Assert.Throws<ArgumentException>(() => JiraIssueAttachments.PrepararEliminacionLote(seleccion));
    }

    [Fact]
    public async Task EliminacionLote_RealizaDeleteEnOrdenEInformaProgreso()
    {
        var ids = new System.Collections.Generic.List<long>();
        var progreso = new System.Collections.Generic.List<(int, int, string)>();
        using var http = new HttpClient(new FakeHandler(req =>
        {
            Assert.Equal(HttpMethod.Delete, req.Method);
            Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
            ids.Add(long.Parse(req.RequestUri!.Segments.Last()));
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }));
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(4, "a.txt", 1, ""), new JiraIssueAttachments.Adjunto(7, "b.txt", 1, "") };
        int eliminados = await JiraIssueAttachments.EliminarLoteAsync(http, Sitio, Correo, Token, seleccion,
            (actual, total, nombre) => progreso.Add((actual, total, nombre)));
        Assert.Equal(2, eliminados);
        Assert.Equal(new long[] { 4, 7 }, ids);
        Assert.Equal(new[] { (1, 2, "a.txt"), (2, 2, "b.txt") }, progreso);
    }

    [Fact]
    public async Task EliminacionLote_ValidaAntesDeEnviar()
    {
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe llamar a Jira")));
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(1, "a.txt", 1, ""), new JiraIssueAttachments.Adjunto(1, "b.txt", 1, "") };
        await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueAttachments.EliminarLoteAsync(http, Sitio, Correo, Token, seleccion));
    }

    [Fact]
    public async Task EliminacionLote_ExplicaErroresParciales()
    {
        int peticiones = 0;
        using var http = new HttpClient(new FakeHandler(_ =>
            ++peticiones == 1 ? new HttpResponseMessage(HttpStatusCode.NoContent) : new HttpResponseMessage(HttpStatusCode.Forbidden)));
        var seleccion = new[] { new JiraIssueAttachments.Adjunto(1, "uno.txt", 1, ""), new JiraIssueAttachments.Adjunto(2, "dos.txt", 1, "") };
        var ex = await Assert.ThrowsAsync<HttpRequestException>(() =>
            JiraIssueAttachments.EliminarLoteAsync(http, Sitio, Correo, Token, seleccion));
        Assert.Contains("1 de 2", ex.Message);
        Assert.Contains("dos.txt", ex.Message);
        Assert.Equal(2, peticiones);
    }

    [Fact]
    public async Task EliminacionLote_RespetaCancelacionAntesDeEnviar()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var http = new HttpClient(new FakeHandler(_ => throw new Exception("No debe llamar a Jira")));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => JiraIssueAttachments.EliminarLoteAsync(
            http, Sitio, Correo, Token, Array.Empty<JiraIssueAttachments.Adjunto>(), ct: cts.Token));
    }

    sealed class FakeHandler(Func<HttpRequestMessage,HttpResponseMessage> fn) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(fn(request));
    }
}
