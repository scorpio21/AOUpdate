using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Visor de resultados; los controles y eventos se definen en el diseñador.</summary>
    public partial class FrmAnalizadorCodigo : Form
    {
        private IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
        private bool analizando;
        private readonly bool modoOscuroActual;

        // Constructor sin argumentos necesario para el diseñador de Visual Studio.
        public FrmAnalizadorCodigo() : this(string.Empty, false) { }

        public FrmAnalizadorCodigo(string carpeta, bool modoOscuro)
        {
            InitializeComponent();
            modoOscuroActual = modoOscuro;
            Icon = IconosAplicacion.Principal;
            txtCarpeta.Text = carpeta ?? string.Empty;
            cboRegla.Items.AddRange(new object[] { "Todas", "ESPACIOS_FINALES", "LINEA_LARGA", "BLOQUE_DUPLICADO", "COMPLEJIDAD_ALTA", "JSON_INVALIDO", "XML_INVALIDO", "PHP_SINTAXIS", "JS_SINTAXIS" });
            cboRegla.SelectedIndex = 0;
            AplicarTema(modoOscuro);
        }

        private void AplicarTema(bool oscuro)
        {
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (Control control in new Control[] { layoutPrincipal, panelCarpeta, panelAcciones, lblCarpeta, lblRegla, lblEstado, chkLinterPhp, chkLinterJs })
            { control.BackColor = fondo; control.ForeColor = texto; }
            foreach (Control control in new Control[] { txtCarpeta, cboRegla, listaHallazgos })
            { control.BackColor = panel; control.ForeColor = texto; }
            foreach (Button boton in new[] { btnExaminar, btnAnalizar, btnCopiar, btnCerrar })
            { boton.FlatStyle = FlatStyle.Flat; boton.UseVisualStyleBackColor = false;
              boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
              boton.ForeColor = texto; }
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog { Description = "Selecciona la carpeta del código que deseas analizar" };
            if (Directory.Exists(txtCarpeta.Text)) dialogo.SelectedPath = txtCarpeta.Text;
            if (dialogo.ShowDialog(this) == DialogResult.OK) txtCarpeta.Text = dialogo.SelectedPath;
        }

        private async void btnAnalizar_Click(object sender, EventArgs e)
        {
            if (analizando) return;
            var carpeta = txtCarpeta.Text.Trim();
            var comprobarPhp = chkLinterPhp.Checked;
            var comprobarJs = chkLinterJs.Checked;
            if (!Directory.Exists(carpeta))
            {
                MessageBox.Show(this, "Selecciona una carpeta válida.", "Análisis de código", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            analizando = true;
            btnAnalizar.Enabled = false; btnExaminar.Enabled = false;
            txtCarpeta.Enabled = false; chkLinterPhp.Enabled = false; chkLinterJs.Enabled = false; lblEstado.Text = "Analizando archivos locales...";
            hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
            MostrarResultados();
            try
            {
                var resumen = await Task.Run(() => AnalizadorCodigoBasico.AnalizarDirectorio(carpeta));
                LinterPhpExterno.Resultado php = null;
                if (comprobarPhp)
                {
                    if (IsDisposed || Disposing) return;
                    lblEstado.Text = "Comprobando sintaxis PHP (php -l)...";
                    php = await LinterPhpExterno.AnalizarAsync(carpeta);
                }
                LinterJavaScriptExterno.Resultado js = null;
                if (comprobarJs)
                {
                    if (IsDisposed || Disposing) return;
                    lblEstado.Text = "Comprobando sintaxis JavaScript (node --check)...";
                    js = await LinterJavaScriptExterno.AnalizarAsync(carpeta);
                }
                if (IsDisposed || Disposing) return;
                hallazgos = resumen.Hallazgos
                    .Concat(php?.Hallazgos ?? Array.Empty<AnalizadorCodigoBasico.Hallazgo>())
                    .Concat(js?.Hallazgos ?? Array.Empty<AnalizadorCodigoBasico.Hallazgo>())
                    .ToArray();
                MostrarResultados();
                lblEstado.Text = $"{resumen.ArchivosAnalizados} archivos · {hallazgos.Count} hallazgos" +
                    (php is null ? string.Empty : $" · PHP: {php.ArchivosComprobados} archivos") +
                    (js is null ? string.Empty : $" · JS: {js.ArchivosComprobados} archivos") +
                    (string.IsNullOrWhiteSpace(php?.Aviso) ? string.Empty : $" · {php.Aviso}") +
                    (string.IsNullOrWhiteSpace(js?.Aviso) ? string.Empty : $" · {js.Aviso}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                if (IsDisposed || Disposing) return;
                lblEstado.Text = "No se pudo completar el análisis.";
                MessageBox.Show(this, ex.Message, "Error al analizar código", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    analizando = false; btnAnalizar.Enabled = true;
                    btnExaminar.Enabled = true; txtCarpeta.Enabled = true; chkLinterPhp.Enabled = true; chkLinterJs.Enabled = true;
                }
            }
        }

        private void MostrarResultados()
        {
            if (IsDisposed || Disposing) return;
            var regla = cboRegla.SelectedItem?.ToString();
            listaHallazgos.BeginUpdate();
            try
            {
                listaHallazgos.Items.Clear();
                foreach (var hallazgo in hallazgos)
                {
                    if (regla != "Todas" && regla != hallazgo.Regla) continue;
                    var item = new ListViewItem(hallazgo.Archivo);
                    item.SubItems.Add(hallazgo.Linea.ToString());
                    item.SubItems.Add(hallazgo.Regla);
                    item.SubItems.Add(hallazgo.Descripcion);
                    item.Tag = hallazgo;
                    listaHallazgos.Items.Add(item);
                }
            }
            finally { listaHallazgos.EndUpdate(); }
            btnCopiar.Enabled = listaHallazgos.SelectedItems.Count > 0;
        }

        private void cboRegla_SelectedIndexChanged(object sender, EventArgs e) => MostrarResultados();
        private void listaHallazgos_SelectedIndexChanged(object sender, EventArgs e) =>
            btnCopiar.Enabled = listaHallazgos.SelectedItems.Count > 0;

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (listaHallazgos.SelectedItems.Count == 0) return;
            var lineas = listaHallazgos.SelectedItems.Cast<ListViewItem>()
                .Select(item => (AnalizadorCodigoBasico.Hallazgo)item.Tag)
                .Select(h => $"{h.Archivo}:{h.Linea} [{h.Regla}] {h.Descripcion}");
            try { Clipboard.SetText(string.Join(Environment.NewLine, lineas)); }
            catch (System.Runtime.InteropServices.ExternalException ex)
            { MessageBox.Show(this, ex.Message, "Portapapeles ocupado", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void listaHallazgos_DoubleClick(object sender, EventArgs e)
        {
            if (analizando || listaHallazgos.SelectedItems.Count == 0) return;
            if (listaHallazgos.SelectedItems[0].Tag is not AnalizadorCodigoBasico.Hallazgo hallazgo) return;
            try
            {
                var ruta = RutaHallazgoCodigo.Resolver(txtCarpeta.Text, hallazgo.Archivo);
                var informacion = new FileInfo(ruta);
                if (!informacion.Exists || informacion.Length > 1024 * 1024)
                {
                    MessageBox.Show(this, "El archivo no existe o supera el límite de lectura de 1 MB.",
                        "Abrir hallazgo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if ((informacion.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException("No se abren enlaces simbólicos.");
                using var visor = new FrmVisorCodigo(ruta, hallazgo.Linea, modoOscuroActual);
                visor.ShowDialog(this);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "No se pudo abrir el hallazgo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
