using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

/// <summary>Issue #56: todos los botones secundarios muestran un icono aunque no se haya elegido ninguno.</summary>
public class IconosPredeterminadosBotonesTests
{
    // Excepciones anteriores a la #56, elegidas a propósito distintas de la sugerencia del catálogo.
    private static readonly HashSet<string> DistintosDeLaSugerencia = new(StringComparer.Ordinal)
    {
        DestinosIconos.IdBoton("FrmIssueGestion", "btnEstado"),
        DestinosIconos.IdBoton("FrmTags", "btnCerrarDialogoTag"),
    };

    [Fact]
    public void TodosLosBotonesSecundariosTienenIconoPredeterminadoDelCatalogo()
    {
        var sinIcono = DestinosIconos.BotonesSecundarios.Where(b => b.IconoPredeterminado == null).Select(b => b.Id).ToList();
        Assert.Empty(sinIcono);
        foreach (var boton in DestinosIconos.BotonesSecundarios)
            Assert.Contains(boton.IconoPredeterminado!, DestinosIconos.CatalogoBotones.Keys);
    }

    [Fact]
    public void IconoPredeterminadoCoincideConElQueSugiereElGestor()
    {
        foreach (var boton in DestinosIconos.BotonesSecundarios.Where(b => !DistintosDeLaSugerencia.Contains(b.Id)))
            Assert.True(DestinosIconos.IconosSugeridosPorAccion[boton.Nombre] == boton.IconoPredeterminado,
                boton.Id + ": predeterminado " + boton.IconoPredeterminado + ", sugerido " + DestinosIconos.IconosSugeridosPorAccion[boton.Nombre]);
    }

    private static readonly IReadOnlyDictionary<string, string> SinPreferencias = new Dictionary<string, string>();

    [Fact]
    public void SinPreferenciasSoloSePruebaElPredeterminado()
    {
        foreach (var boton in DestinosIconos.BotonesSecundarios)
            Assert.Equal(new[] { boton.IconoPredeterminado! }, boton.IconosCandidatos(SinPreferencias));
    }

    [Fact]
    public void LoElegidoEnElGestorMandaYElPredeterminadoEsElRespaldo()
    {
        var boton = DestinosIconos.BotonesSecundarios.First(b => b.Id == DestinosIconos.IdBoton("FrmStash", "btnCerrar"));
        var elegido = DestinosIconos.CatalogoBotones.Keys.First(k => k != boton.IconoPredeterminado);
        var candidatos = boton.IconosCandidatos(new Dictionary<string, string> { [boton.Id] = elegido }).ToArray();
        Assert.Equal(new[] { elegido, boton.IconoPredeterminado! }, candidatos);
    }

    [Fact]
    public void ElegirElPredeterminadoNoLoRepite()
    {
        var boton = DestinosIconos.BotonesSecundarios.First();
        Assert.Single(boton.IconosCandidatos(new Dictionary<string, string> { [boton.Id] = boton.IconoPredeterminado! }));
    }

    [Fact]
    public void LaPreferenciaDeOtroBotonNoCambiaEste()
    {
        var stash = DestinosIconos.BotonesSecundarios.First(b => b.Id == DestinosIconos.IdBoton("FrmStash", "btnCerrar"));
        var tags = DestinosIconos.BotonesSecundarios.First(b => b.Id == DestinosIconos.IdBoton("FrmTags", "btnCerrar"));
        var preferencias = new Dictionary<string, string> { [tags.Id] = "IconoBtnGuardar" };
        Assert.Equal("IconoBtnGuardar", tags.IconosCandidatos(preferencias).First());
        Assert.Equal(new[] { stash.IconoPredeterminado! }, stash.IconosCandidatos(preferencias));
    }

    [Fact]
    public void RestaurarElBotonDevuelveSuIconoPredeterminadoTrasGuardarYCargar()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string ruta = Path.Combine(carpeta, "iconos.json");
        try
        {
            var boton = DestinosIconos.BotonesSecundarios.First(b => b.Id == DestinosIconos.IdBoton("FrmStash", "btnCerrar"));
            PreferenciasIconos.Guardar(ruta, new() { [boton.Id] = "IconoBtnGuardar" });
            Assert.Equal("IconoBtnGuardar", boton.IconosCandidatos(PreferenciasIconos.Cargar(ruta)).First());

            var preferencias = PreferenciasIconos.Cargar(ruta);
            preferencias.Remove(boton.Id);   // «Restaurar» en el Gestor de iconos
            PreferenciasIconos.Guardar(ruta, preferencias);
            Assert.Equal(new[] { boton.IconoPredeterminado! }, boton.IconosCandidatos(PreferenciasIconos.Cargar(ruta)));
        }
        finally { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
    }

    [Fact]
    public void ElTextoNoRepiteConSimbolosLoQueYaMuestraElIcono()
    {
        foreach (var tipo in DestinosIconos.BotonesSecundarios.Select(b => b.Tipo).Distinct())
        {
            var ruta = Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", tipo + ".Designer.txt");
            if (!File.Exists(ruta)) continue;
            var disenador = Disenador.Desde(File.ReadAllText(ruta));
            foreach (var boton in DestinosIconos.BotonesSecundarios.Where(b => b.Tipo == tipo && disenador.Existe(b.Control)))
            {
                var texto = disenador.Control(boton.Control).Propiedad("Text");
                if (string.IsNullOrEmpty(texto) || texto.StartsWith("\"", StringComparison.Ordinal)) continue;
                Assert.True(char.IsLetterOrDigit(texto[0]) && (char.IsLetterOrDigit(texto[^1]) || ".)…".Contains(texto[^1])),
                    boton.Id + ": «" + texto + "»");
            }
        }
    }
}
