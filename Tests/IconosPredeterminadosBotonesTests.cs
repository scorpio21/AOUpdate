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
