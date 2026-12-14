using AOUpdate.Core;
using Xunit;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;

public class IssueMarkdownTests
{
    [Fact] public void SaltosDeLineaMarkdownSeConservan()
    {
        const string remoto = "## Título\n\n- uno\n- dos\n";
        string windows = IssueMarkdown.SaltosWindows(remoto);
        Assert.Equal("## Título\r\n\r\n- uno\r\n- dos\r\n", windows);
        Assert.Equal(remoto, IssueMarkdown.NormalizarSaltos(windows));
        Assert.Equal(windows, IssueMarkdown.SaltosWindows(windows));
        Assert.Equal("a\nb\nc", IssueMarkdown.NormalizarSaltos("a\rb\r\nc"));
    }
    [Fact] public void FormatosBasicos()
    {
        var partes = IssueMarkdown.Renderizar("## Título\n**fuerte** *suave* `x`\n- [x] hecho");
        Assert.Contains(partes, x => x.Encabezado == 2 && x.Texto == "Título");
        Assert.Contains(partes, x => x.Negrita && x.Texto == "fuerte");
        Assert.Contains(partes, x => x.Cursiva && x.Texto == "suave");
        Assert.Contains(partes, x => x.Codigo && x.Texto == "x");
        Assert.Contains(partes, x => x.Texto.Contains("☑ hecho"));
    }
    [Fact] public void HtmlYReferenciasSonTexto()
    {
        var texto = string.Concat(IssueMarkdown.Renderizar("<script>alert(1)</script> ![foto](https://example.com/a)").Select(x => x.Texto));
        Assert.Contains("<script>", texto);
        Assert.Contains("[Imagen: foto]", texto);
    }
    [Fact] public void BloqueNoInterpretaMarkdown() => Assert.Contains(IssueMarkdown.Renderizar("```\n**literal**\n```"), x => x.Codigo && x.Texto == "**literal**");
    [Fact] public void SeleccionYPlantilla() { Assert.Equal("**abc**", IssueMarkdown.Envolver("abc", "**", "**", "texto")); Assert.Equal("*texto*", IssueMarkdown.Envolver("", "*", "*", "texto")); }
    [Fact] public async Task PatchSoloContenido()
    {
        using var http = new HttpClient(new Simulado());
        await GitHubIssueEditing.ActualizarAsync(http,"owner/repo",40,"Título","**texto**","token",CancellationToken.None);
    }
    [Fact] public async Task RechazaTituloVacio()
    {
        using var http = new HttpClient(new Simulado());
        await Assert.ThrowsAsync<System.ArgumentException>(() => GitHubIssueEditing.ActualizarAsync(http,"owner/repo",40," ","","token",CancellationToken.None));
    }
    private sealed class Simulado : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Patch, req.Method);
            Assert.Equal("https://api.github.com/repos/owner/repo/issues/40", req.RequestUri!.AbsoluteUri);
            Assert.Equal("Bearer",req.Headers.Authorization!.Scheme);
            using var doc = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            Assert.Equal(2, doc.RootElement.EnumerateObject().Count());
            Assert.Equal("Título",doc.RootElement.GetProperty("title").GetString());
            Assert.Equal("**texto**",doc.RootElement.GetProperty("body").GetString());
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
