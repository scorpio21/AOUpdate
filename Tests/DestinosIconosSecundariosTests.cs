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
        // Los botones de selectores se crean exclusivamente en ejecución.
        string gestion = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmIssueGestion.txt"));
        foreach (string control in new[] { "btnSeleccionarEtiquetas", "btnSeleccionarAsignados", "btnAplicarSeleccionIssue", "btnCancelarSeleccionIssue" })
        {
            Assert.Contains("\"" + control + "\"", gestion);
            esperados.Add(DestinosIconos.IdBoton("FrmIssueGestion", control));
        }
        string commit = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmMensajeCommit.txt"));
        foreach (string control in new[] { "btnElegirIssue", "btnCancelarElegirIssue", "btnComentariosDetalleIssue", "btnAbrirDetalleIssue", "btnGestionarDetalleIssue", "btnCerrarDetalleIssue" })
        {
            Assert.Contains("\"" + control + "\"", commit);
            esperados.Add(DestinosIconos.IdBoton("FrmMensajeCommit", control));
        }
        string revisiones = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmSolicitudesRevision.txt"));
        Assert.Contains("\"btnCargarRepos\"", revisiones);
        esperados.Add(DestinosIconos.IdBoton("FrmSolicitudesRevision", "btnCargarRepos"));
        esperados.Add(DestinosIconos.IdBoton("FrmAOgodot", "btnConfirmarPublicarRama"));
        esperados.Add(DestinosIconos.IdBoton("FrmAOgodot", "btnCancelarPublicarRama"));
        string publicar = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmPublicarRevision.txt"));
        foreach (string control in new[] { "btnConfirmarPublicarRevision", "btnNoPublicarRevision" })
        {
            Assert.Contains("\"" + control + "\"", publicar);
            esperados.Add(DestinosIconos.IdBoton("FrmPublicarRevision", control));
        }
        string tags = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmTags.txt"));
        foreach (string control in new[] { "btnConfirmarDialogoTag", "btnCerrarDialogoTag" })
        {
            Assert.Contains("\"" + control + "\"", tags);
            esperados.Add(DestinosIconos.IdBoton("FrmTags", control));
        }
        // Los botones del gestor y editor de etiquetas se crean en ejecución.
        string etiquetas = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmGitHubLabels.txt"));
        foreach (string control in new[] { "btnEditarEtiqueta", "btnEliminarEtiqueta", "btnColorEdicionEtiqueta", "btnGuardarEdicionEtiqueta", "btnCancelarEdicionEtiqueta" })
        {
            Assert.Contains("Name = \"" + control + "\"", etiquetas);
            esperados.Add(DestinosIconos.IdBoton("FrmGitHubLabels", control));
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
