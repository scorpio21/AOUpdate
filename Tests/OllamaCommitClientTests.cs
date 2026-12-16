using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public sealed class OllamaCommitClientTests
{
    [Theory]
    [InlineData("http://127.0.0.1:11434")]
    [InlineData("http://localhost:11434/")]
    [InlineData("http://[::1]:11434")]
    [InlineData("https://localhost:8443")]
    public void AceptaSoloServidoresLocales(string url) =>
        Assert.NotNull(OllamaCommitClient.ValidarServidor(url));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("127.0.0.1:11434")]
    [InlineData("http://192.168.1.20:11434")]
    [InlineData("http://ollama.example.com:11434")]
    [InlineData("ftp://localhost/")]
    [InlineData("file:///C:/x")]
    [InlineData("http://user:pass@localhost:11434")]
    public void RechazaServidoresRemotosOInvalidos(string url) =>
        Assert.Null(OllamaCommitClient.ValidarServidor(url));

    [Fact]
    public void PeticionIncluyeBorradorCompletoYRecortaElDiff()
    {
        string borrador = "feat: actualizar A\r\n\r\nModificados:\r\n- Core/A.cs (+3 -1)";
        string diff = new string('x', 500);
        string texto = OllamaCommitClient.ConstruirPeticionUsuario(borrador, diff, 100);
        Assert.Contains("- Core/A.cs (+3 -1)", texto);
        Assert.Contains("diff recortado: 400 caracteres omitidos", texto);
        Assert.DoesNotContain(new string('x', 101), texto);
    }

    [Fact]
    public void PeticionSinDiffLoIndica() =>
        Assert.Contains("(sin diff disponible)", OllamaCommitClient.ConstruirPeticionUsuario("fix: x", ""));

    [Fact]
    public void CuerpoDesactivaRazonamientoYNoUsaStreaming()
    {
        string json = OllamaCommitClient.CuerpoChat("qwen2.5:7b", "hola", true);
        Assert.Contains("\"stream\":false", json);
        Assert.Contains("\"think\":false", json);
        Assert.Contains("\"model\":\"qwen2.5:7b\"", json);
        Assert.DoesNotContain("\"think\"", OllamaCommitClient.CuerpoChat("m", "u", false));
    }

    [Fact]
    public void RespuestaQuitaRazonamientoVallasYComillas()
    {
        string json = "{\"message\":{\"role\":\"assistant\",\"content\":\"<think>pienso</think>\\n```text\\nfeat: algo\\n\\n- uno\\n```\"}}";
        Assert.Equal("feat: algo\r\n\r\n- uno", OllamaCommitClient.LeerRespuesta(json));
    }

    [Fact]
    public void RespuestaQuitaEtiquetaInicial() =>
        Assert.Equal("feat: suma", OllamaCommitClient.Limpiar("Commit message: \"feat: suma\""));

    [Fact]
    public void RespuestaSinMensajeFalla() =>
        Assert.Throws<InvalidOperationException>(() => OllamaCommitClient.LeerRespuesta("{\"error\":\"x\"}"));

    [Fact]
    public void ListaModelosOrdenada()
    {
        var modelos = OllamaCommitClient.LeerModelos("{\"models\":[{\"name\":\"qwen2.5:7b\"},{\"name\":\"gemma4:latest\"},{\"x\":1}]}");
        Assert.Equal(new[] { "gemma4:latest", "qwen2.5:7b" }, modelos);
    }

    [Fact]
    public void MotivoLegibleSegunExcepcion()
    {
        Assert.Contains("no responde", OllamaCommitClient.Motivo(new HttpRequestException("x")));
        Assert.Contains("tardó demasiado", OllamaCommitClient.Motivo(new OperationCanceledException()));
        Assert.Equal("propio", OllamaCommitClient.Motivo(new InvalidOperationException("propio")));
    }

    [Fact]
    public async Task ServidorRemotoNoSeLlegaAConsultar()
    {
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            OllamaCommitClient.GenerarAsync(new OllamaAjustes("http://10.0.0.5:11434", "m"), "u", CancellationToken.None));
        Assert.Contains("este equipo", ex.Message);
    }
}
