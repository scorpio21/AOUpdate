using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmPrimerCommitProyecto : Form
    {
        private readonly string carpeta = "";
        private CancellationTokenSource operacion;
        public FrmPrimerCommitProyecto() { InitializeComponent(); IconosPersonalizadosVentana.Registrar(this); }
        public FrmPrimerCommitProyecto(string ruta, bool oscuro) : this()
        {
            Icon = IconosAplicacion.PrimerCommitProyecto;
            carpeta = ruta;
            BackColor = oscuro ? Color.FromArgb(30,32,37) : Color.WhiteSmoke;
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(29,39,52);
            lista.BackColor = txtMensaje.BackColor = oscuro ? Color.FromArgb(42,45,52) : Color.White;
            lista.ForeColor = txtMensaje.ForeColor = ForeColor;
            foreach (var b in new[] { btnCargar, btnTodos, btnNinguno, btnCommit, btnCerrar })
            { b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false; b.BackColor = oscuro ? Color.FromArgb(58,65,78) : Color.FromArgb(223,233,243); b.ForeColor = ForeColor; }
            TemaControlesOscuro.AplicarBarraTitulo(this, oscuro);
        }
        private async void btnCargar_Click(object sender, EventArgs e)
        {
            if (operacion != null || carpeta.Length == 0) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            operacion = fuente; Activar(false); lista.Items.Clear();
            try
            {
                var archivos = await PrimerCommitProyecto.ListarAsync(carpeta, fuente.Token);
                if (IsDisposed || Disposing) return;
                foreach (var a in archivos) { var item = new ListViewItem(a.Ruta) { Tag = a }; item.SubItems.Add(a.Bytes.ToString()); item.SubItems.Add(a.Aviso); lista.Items.Add(item); item.Checked = a.Permitido && a.Aviso.Length == 0; }
                ColumnasAdaptables.Actualizar(lista);
                lblEstado.Text = $"{archivos.Count} archivos. Revisa la selección; la detección de secretos no es exhaustiva.";
            }
            catch (Exception ex) { if (!IsDisposed && !Disposing) lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message); }
            finally { operacion = null; if (!IsDisposed && !Disposing) Activar(true); }
        }
        private void Activar(bool activo) { btnCargar.Enabled = btnTodos.Enabled = btnNinguno.Enabled = btnCommit.Enabled = lista.Enabled = txtMensaje.Enabled = activo; }
        private void lista_ItemCheck(object sender, ItemCheckEventArgs e) { if (lista.Items[e.Index].Tag is PrimerCommitProyecto.Archivo a && !a.Permitido) e.NewValue = CheckState.Unchecked; }
        private void btnTodos_Click(object sender, EventArgs e) { foreach (ListViewItem i in lista.Items) if (i.Tag is PrimerCommitProyecto.Archivo a && a.Permitido && a.Aviso.Length == 0) i.Checked = true; }
        private void btnNinguno_Click(object sender, EventArgs e) { foreach (ListViewItem i in lista.Items) i.Checked = false; }
        private async void btnCommit_Click(object sender, EventArgs e)
        {
            if (operacion != null || carpeta.Length == 0) return;
            var seleccion = lista.CheckedItems.Cast<ListViewItem>().Select(i => i.Text).ToArray();
            if (seleccion.Length == 0 || string.IsNullOrWhiteSpace(txtMensaje.Text)) { lblEstado.Text = "Selecciona archivos e introduce un mensaje."; return; }
            if (FrmDialogoTematico.Mostrar(this, $"¿Preparar y crear el primer commit local con {seleccion.Length} archivos? No se realizará push. Revisa posibles secretos.", "Primer commit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            operacion = fuente; Activar(false);
            try { await PrimerCommitProyecto.CommitAsync(carpeta, seleccion, txtMensaje.Text, fuente.Token); if (!IsDisposed && !Disposing) { FrmDialogoTematico.Mostrar(this,"Primer commit local completado."); Close(); } }
            catch (Exception ex) { if (!IsDisposed && !Disposing) lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message) + " Revisa el índice y el historial antes de repetir."; }
            finally { operacion = null; if (!IsDisposed && !Disposing) Activar(true); }
        }
        protected override void OnFormClosing(FormClosingEventArgs e) { base.OnFormClosing(e); if (!e.Cancel) operacion?.Cancel(); }
    }
}
