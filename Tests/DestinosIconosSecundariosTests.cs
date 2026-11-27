using System.Text.RegularExpressions;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class DestinosIconosSecundariosTests
{
    [Fact]
    public void IdentificadoresSonUnicosEIndependientesDeLosPrincipales()
    {
        var ids = DestinosIconos.BotonesSecundarios.Select(b => b.Id)
            .Concat(DestinosIconos.BotonesPrincipales.Select(b => DestinosIconos.IdBoton("FrmAOgodot", b.Control)))
            .Concat(DestinosIconos.Ventanas.Select(v => DestinosIconos.IdVentana(v.Tipo))).ToArray();
        Assert.Equal(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.Contains("boton:FrmTags:btnCerrar", ids);
        Assert.Contains("boton:FrmGraficoCommits:btnCopiarSha", ids);
    }

    [Fact]
    public void CatalogoCoincideConBotonesDelDisenador()
    {
        var tipos = DestinosIconos.Ventanas.Select(v => v.Tipo).Where(t => t != "FrmAOgodot")
            .Append("FrmGraficoCommits");
        var excluidos = new HashSet<string>(StringComparer.Ordinal)
        {
            "FrmBitbucketConfiguracion:btnVerToken", "FrmConsultaJira:btnVerToken", "FrmMensajeCommit:btnVerTokenIssue", "FrmSolicitudesRevision:btnVerToken",
            "FrmGestorIconos:muestraMenu", "FrmGestorIconos:muestraBoton"
        };
        var esperados = new HashSet<string>(StringComparer.Ordinal);
        foreach (string tipo in tipos)
        {
            string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", tipo + ".Designer.txt"));
            foreach (Match m in Regex.Matches(fuente, @"\b(\w+)\s*=\s*new\s+(?:System\.Windows\.Forms\.)?Button\s*\(\)"))
            {
                string control = m.Groups[1].Value;
                if (excluidos.Contains(tipo + ":" + control)) continue;
                Assert.Matches(@"\b" + control + "\\.Name\\s*=\\s*\"" + control + "\"", fuente);
                esperados.Add(DestinosIconos.IdBoton(tipo, control));
            }
        }
        Assert.Equal(esperados.OrderBy(x => x, StringComparer.Ordinal),
            DestinosIconos.BotonesSecundarios.Select(b => b.Id).OrderBy(x => x, StringComparer.Ordinal));
    }

    [Fact]
    public void RestaurarUnBotonNoAlteraOtroConElMismoNombre()
    {
        string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "iconos.json");
        try
        {
            string tags = DestinosIconos.IdBoton("FrmTags", "btnCerrar");
            string stash = DestinosIconos.IdBoton("FrmStash", "btnCerrar");
            string ventana = DestinosIconos.IdVentana("FrmTags");
            PreferenciasIconos.Guardar(ruta, new() { [tags] = "IconoTagsVentana", [stash] = "IconoStashVentana", [ventana] = "IconoPrincipalVentana" });
            var preferencias = PreferenciasIconos.Cargar(ruta);
            Assert.True(preferencias.Remove(tags));
            PreferenciasIconos.Guardar(ruta, preferencias);
            var final = PreferenciasIconos.Cargar(ruta);
            Assert.False(final.ContainsKey(tags));
            Assert.Equal("IconoStashVentana", final[stash]);
            Assert.Equal("IconoPrincipalVentana", final[ventana]);
        }
        finally { if (Directory.Exists(Path.GetDirectoryName(ruta))) Directory.Delete(Path.GetDirectoryName(ruta)!, true); }
    }
}
