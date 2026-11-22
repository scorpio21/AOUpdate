using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public class JiraIssueEditingTests
    {
        [Fact] public void UrlConsulta_ValidaClave() =>
            Assert.Equal("https://empresa.atlassian.net/rest/api/3/issue/AO-2?fields=summary,description",
                JiraIssueEditing.UrlConsulta("https://empresa.atlassian.net", "ao-2").ToString());
        [Fact] public void UrlEdicion_ValidaSitio() =>
            Assert.Throws<ArgumentException>(() => JiraIssueEditing.UrlEdicion("http://ejemplo.com", "AO-1"));
        [Fact] public void Parsear_DescripcionVacia() =>
            Assert.Equal("", JiraIssueEditing.Parsear("{\"key\":\"AO-1\",\"fields\":{\"summary\":\"Prueba\",\"description\":null}}", "AO-1").Descripcion);
        [Fact] public void Parsear_Parrafos()
        {
            var datos = JiraIssueEditing.Parsear("{\"key\":\"AO-1\",\"fields\":{\"summary\":\"Prueba\",\"description\":{\"type\":\"doc\",\"version\":1,\"content\":[{\"type\":\"paragraph\",\"content\":[{\"type\":\"text\",\"text\":\"uno\"}]},{\"type\":\"paragraph\",\"content\":[{\"type\":\"text\",\"text\":\"dos\"}]}]}}}", "AO-1");
            Assert.True(datos.DescripcionEditable);
            Assert.Equal("uno\ndos", datos.Descripcion);
        }
        [Fact] public void Parsear_Rico_NoEsEditable()
        {
            var datos = JiraIssueEditing.Parsear("{\"key\":\"AO-1\",\"fields\":{\"summary\":\"Prueba\",\"description\":{\"type\":\"doc\",\"version\":1,\"content\":[{\"type\":\"heading\",\"attrs\":{\"level\":2},\"content\":[{\"type\":\"text\",\"text\":\"A\"}]}]}}}", "AO-1");
            Assert.False(datos.DescripcionEditable);
        }
        [Fact] public void Parsear_DescripcionSinContenido()
        {
            var datos = JiraIssueEditing.Parsear("""{"key":"AO-2","fields":{"summary":"Prueba","description":{"type":"doc","version":1,"content":[]}}}""", "AO-2");
            Assert.True(datos.DescripcionEditable);
            Assert.Empty(datos.Descripcion);
        }
        [Fact] public void Parsear_SaltosDeLineaADF()
        {
            var datos = JiraIssueEditing.Parsear("""{"key":"AO-2","fields":{"summary":"Prueba","description":{"type":"doc","version":1,"content":[{"type":"paragraph","content":[{"type":"text","text":"Primera"},{"type":"hardBreak"},{"type":"text","text":"Segunda"}]}]}}}""", "AO-2");
            Assert.True(datos.DescripcionEditable);
            Assert.Equal("Primera\nSegunda", datos.Descripcion);
        }
        [Fact] public void Parsear_OtraClave_Falla() =>
            Assert.Throws<FormatException>(() => JiraIssueEditing.Parsear("{\"key\":\"AO-2\",\"fields\":{\"summary\":\"Prueba\"}}", "AO-1"));
        [Fact] public void Cuerpo_SoloResumen_NoIncluyeDescripcion()
        {
            using var doc = JsonDocument.Parse(JiraIssueEditing.CuerpoActualizar("Nuevo", "original", true, false));
            Assert.Equal("Nuevo", doc.RootElement.GetProperty("fields").GetProperty("summary").GetString());
            Assert.False(doc.RootElement.GetProperty("fields").TryGetProperty("description", out _));
        }
        [Fact] public void Cuerpo_SoloDescripcion_UsaADF()
        {
            using var doc = JsonDocument.Parse(JiraIssueEditing.CuerpoActualizar("original", "uno\ndos", false, true));
            var fields = doc.RootElement.GetProperty("fields");
            Assert.False(fields.TryGetProperty("summary", out _));
            Assert.Equal("doc", fields.GetProperty("description").GetProperty("type").GetString());
            Assert.Equal(2, fields.GetProperty("description").GetProperty("content").GetArrayLength());
        }
        [Fact] public void Cuerpo_ResumenInvalido_Falla() =>
            Assert.Throws<ArgumentException>(() => JiraIssueEditing.CuerpoActualizar("", "", true, false));
        [Fact] public void Cuerpo_SinCambios_Falla() =>
            Assert.Throws<ArgumentException>(() => JiraIssueEditing.CuerpoActualizar("", "", false, false));
        [Fact] public void Cuerpo_DescripcionLarga_Falla() =>
            Assert.Throws<ArgumentException>(() => JiraIssueEditing.CuerpoActualizar("", new string('x', 30001), false, true));
        [Fact] public async Task Actualizar_UsaPutYNoEnviaTokenEnCuerpo()
        {
            var handler = new FakeHandler(async req =>
            {
                Assert.Equal(HttpMethod.Put, req.Method);
                Assert.Equal("/rest/api/3/issue/AO-2", req.RequestUri!.AbsolutePath);
                Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
                var body = await req.Content!.ReadAsStringAsync();
                Assert.DoesNotContain("secreto", body);
                Assert.Equal("Cambiado", JsonDocument.Parse(body).RootElement.GetProperty("fields").GetProperty("summary").GetString());
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            });
            using var http = new HttpClient(handler);
            await JiraIssueEditing.ActualizarAsync(http, "https://empresa.atlassian.net", "correo@ejemplo.com", "secreto",
                "AO-2", "Cambiado", "", true, false);
        }
        [Fact] public async Task Actualizar_SinPermiso_LanzaError()
        {
            using var http = new HttpClient(new FakeHandler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden))));
            await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueEditing.ActualizarAsync(http,
                "https://empresa.atlassian.net", "correo@ejemplo.com", "secreto", "AO-2", "Cambio", "", true, false));
        }
        private sealed class FakeHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> fn;
            public FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> fn) => this.fn = fn;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => fn(request);
        }
    }
}
