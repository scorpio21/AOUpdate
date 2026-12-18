using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

/// <summary>Issue #57: todas las opciones de los menús desplegables tienen un icono actual por defecto.</summary>
public class IconosMenuTests
{
    // Títulos de la barra y accesos de la derecha: tienen su propia presentación.
    private static readonly string[] SinIconoDeCatalogo =
    {
        "archivoToolStripMenuItem", "gitToolStripMenuItem", "herramientasToolStripMenuItem",
        "aparienciaToolStripMenuItem", "ayudaToolStripMenuItem",
        "cambiarTemaRapidoToolStripMenuItem", "comfiguraciònAvanzadaToolStripMenuItem",
    };

    [Fact]
    public void CadaOpcionDelMenuTieneIconoYNoSobraNinguno()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        var opciones = new List<string>();
        void Recorrer(string nombre)
        {
            foreach (var hijo in disenador.Control(nombre).Elementos.Where(disenador.Existe))
            {
                if (disenador.Control(hijo).Tipo == "ToolStripMenuItem") opciones.Add(hijo);
                Recorrer(hijo);
            }
        }
        Recorrer("menuStrip1");
        var esperadas = opciones.Except(SinIconoDeCatalogo).OrderBy(n => n, StringComparer.Ordinal);
        Assert.Equal(esperadas, DestinosIconos.IconosMenu.Keys.OrderBy(n => n, StringComparer.Ordinal));
    }

    [Fact]
    public void LosIconosDelMenuExistenYElCargadorLosAcepta()
    {
        var recursos = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "IconFixtures", "Resources.xml")).Root!
            .Elements("data").Select(d => (string?)d.Attribute("name")).ToHashSet();
        foreach (var (opcion, clave) in DestinosIconos.IconosMenu)
        {
            Assert.True(recursos.Contains(clave), opcion + " → " + clave);
            // FrmGestorIconos.IconoRecurso solo carga claves del catálogo de botones o «Icono…Ventana»;
            // con otra (p. ej. IconoGestionEtiquetasAsignados) la opción se quedaba sin icono.
            bool cargable = DestinosIconos.CatalogoBotones.ContainsKey(clave) ||
                (clave.StartsWith("Icono", StringComparison.Ordinal) && clave.EndsWith("Ventana", StringComparison.Ordinal));
            Assert.True(cargable, opcion + " → " + clave + " no lo carga el gestor de iconos");
        }
    }

    [Fact]
    public void CadaOpcionConIconoTieneAyudaConTituloYTexto()
    {
        var conAyuda = DestinosIconos.IconosMenu.Keys.Append("cambiarTemaRapidoToolStripMenuItem").OrderBy(n => n, StringComparer.Ordinal);
        Assert.Equal(conAyuda, AyudasMenu.Opciones.Keys.OrderBy(n => n, StringComparer.Ordinal));
        foreach (var (opcion, (titulo, texto)) in AyudasMenu.Opciones)
        {
            Assert.False(string.IsNullOrWhiteSpace(titulo), opcion);
            Assert.True(texto.Length > 10 && texto.EndsWith('.'), opcion + ": «" + texto + "»");
        }
    }

    [Fact]
    public void ElMenuPrincipalNoUsaLaAyudaNativaDeWindows()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        foreach (var opcion in AyudasMenu.Opciones.Keys.Append("comfiguraciònAvanzadaToolStripMenuItem"))
            Assert.Null(disenador.Control(opcion).Propiedad("ToolTipText"));
    }
}
