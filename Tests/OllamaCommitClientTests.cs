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
    [Fact]
    public void CuerpoEnDirectoPideStreaming()
    {
        Assert.Contains("\"stream\":true", OllamaCommitClient.CuerpoChat("m", "u", true, enDirecto: true));
        Assert.Contains("\"stream\":false", OllamaCommitClient.CuerpoChat("m", "u", true));
    }

    [Fact]
    public void FragmentoDevuelveContenidoYFin()
    {
        Assert.Equal("feat", OllamaCommitClient.LeerFragmento("{\"message\":{\"role\":\"assistant\",\"content\":\"feat\"},\"done\":false}", out bool fin));
        Assert.False(fin);
        Assert.Equal("", OllamaCommitClient.LeerFragmento("{\"message\":{\"role\":\"assistant\",\"content\":\"\"},\"done\":true}", out fin));
        Assert.True(fin);
    }

    [Fact]
    public void FragmentoConErrorFalla()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => OllamaCommitClient.LeerFragmento("{\"error\":\"modelo roto\"}", out _));
        Assert.Contains("modelo roto", ex.Message);
    }

    [Fact]
    public async Task LecturaEnDirectoAcumulaYAvisa()
    {
        var lineas = string.Join("\n",
            "{\"message\":{\"content\":\"feat: algo\"},\"done\":false}",
            "",
            "{\"message\":{\"content\":\"\\n\\n- detalle\"},\"done\":false}",
            "{\"message\":{\"content\":\"\"},\"done\":true}",
            "{\"message\":{\"content\":\"no debe leerse\"},\"done\":false}");
        var avisos = new List<string>();
        string texto = await OllamaCommitClient.LeerEnDirectoAsync(new StringReader(lineas), new ProgresoInmediato(avisos), CancellationToken.None);
        Assert.Equal("feat: algo\n\n- detalle", texto);
        Assert.Equal(new[] { "feat: algo", "feat: algo\n\n- detalle" }, avisos);
    }

    [Fact]
    public void ParaMostrarUsaSaltosDeWindows() =>
        Assert.Equal("a\r\nb\r\nc", OllamaCommitClient.ParaMostrar("a\nb\r\nc"));

    // Issue #51: estilo e idioma del mensaje generado con IA.
    [Fact]
    public void InstruccionesPorDefectoSonTituloYVinetasEnEspanol()
    {
        string s = OllamaCommitClient.Instrucciones(null, null);
        Assert.Contains("en español", s);
        Assert.Contains("viñetas", s);
        Assert.Equal(s, OllamaCommitClient.Instrucciones(OllamaCommitClient.EstiloVinetas, OllamaCommitClient.IdiomaEspanol));
    }

    [Fact]
    public void InstruccionesSoloTituloNoPidenViñetas()
    {
        string s = OllamaCommitClient.Instrucciones(OllamaCommitClient.EstiloTitulo, OllamaCommitClient.IdiomaEspanol);
        Assert.Contains("una sola línea", s);
        Assert.Contains("sin viñetas", s);
    }

    [Fact]
    public void InstruccionesEnInglesSeEscribenEnIngles()
    {
        string s = OllamaCommitClient.Instrucciones(OllamaCommitClient.EstiloVinetas, OllamaCommitClient.IdiomaIngles);
        Assert.Contains("in English", s);
        Assert.DoesNotContain("español", s);
        Assert.Contains("a single line", OllamaCommitClient.Instrucciones(OllamaCommitClient.EstiloTitulo, OllamaCommitClient.IdiomaIngles));
    }

    [Fact]
    public void CuerpoUsaLasInstruccionesIndicadas() =>
        Assert.Contains("in English", OllamaCommitClient.CuerpoChat("m", "u", true, instrucciones: OllamaCommitClient.Instrucciones("vinetas", "en")));

    [Fact]
    public void SoloTituloConservaLaPrimeraLinea()
    {
        Assert.Equal("feat: algo", OllamaCommitClient.AplicarEstilo("feat: algo\r\n\r\n- detalle", OllamaCommitClient.EstiloTitulo));
        Assert.Equal("feat: algo\r\n\r\n- detalle", OllamaCommitClient.AplicarEstilo("feat: algo\r\n\r\n- detalle", OllamaCommitClient.EstiloVinetas));
    }

    [Fact]
    public void AjustesPorDefectoMantienenElComportamientoAnterior()
    {
        var a = new OllamaAjustes("http://127.0.0.1:11434", "m");
        Assert.Equal(OllamaCommitClient.EstiloVinetas, a.Estilo);
        Assert.Equal(OllamaCommitClient.IdiomaEspanol, a.Idioma);
    }

    // Issue #55: conversión entre la posición del desplegable y el valor guardado, fuera del formulario.
    [Theory]
    [InlineData("vinetas", 0)]
    [InlineData("titulo", 1)]
    [InlineData("", 0)]
    [InlineData(null, 0)]
    [InlineData("desconocido", 0)]
    public void IndiceDelEstiloGuardado(string? guardado, int esperado) =>
        Assert.Equal(esperado, OllamaCommitClient.Indice(OllamaCommitClient.Estilos, guardado));

    [Fact]
    public void OpcionElegidaSeGuardaYVuelveALaMismaPosicion()
    {
        Assert.Equal("titulo", OllamaCommitClient.Opcion(OllamaCommitClient.Estilos, 1));
        Assert.Equal("en", OllamaCommitClient.Opcion(OllamaCommitClient.Idiomas, 1));
        Assert.Equal("es", OllamaCommitClient.Opcion(OllamaCommitClient.Idiomas, -1));
        Assert.Equal("vinetas", OllamaCommitClient.Opcion(OllamaCommitClient.Estilos, 7));
        for (int i = 0; i < OllamaCommitClient.Idiomas.Length; i++)
            Assert.Equal(i, OllamaCommitClient.Indice(OllamaCommitClient.Idiomas, OllamaCommitClient.Opcion(OllamaCommitClient.Idiomas, i)));
    }
    private sealed class ProgresoInmediato(List<string> avisos) : IProgress<string>
    {
        public void Report(string value) => avisos.Add(value);
    }
}
