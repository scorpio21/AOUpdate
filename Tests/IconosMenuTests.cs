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
    public void LosIconosDelMenuExistenEnLosRecursos()
    {
        var recursos = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "IconFixtures", "Resources.xml")).Root!
            .Elements("data").Select(d => (string?)d.Attribute("name")).ToHashSet();
        foreach (var (opcion, clave) in DestinosIconos.IconosMenu)
            Assert.True(recursos.Contains(clave), opcion + " → " + clave);
    }
}
