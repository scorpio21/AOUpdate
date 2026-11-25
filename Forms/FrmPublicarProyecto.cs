using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmPublicarProyecto : Form
    {
        private CancellationTokenSource inspeccion;
        private bool usoReal;
        private bool temaOscuro;
        public FrmPublicarProyecto() { InitializeComponent(); }
        public FrmPublicarProyecto(string carpeta, bool oscuro) : this()
        {
            usoReal = true;
            temaOscuro = oscuro;
            cboPlantilla.SelectedIndex = 0;
            txtCarpeta.Text = Directory.Exists(carpeta) ? carpeta : string.Empty;
            BackColor = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            foreach (var texto in new[] { txtCarpeta, txtResultado, txtRama, txtGitignore })
            {
                texto.BackColor = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
                texto.ForeColor = ForeColor;
            }
            cboPlantilla.BackColor = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            cboPlantilla.ForeColor = ForeColor;
            foreach (var boton in new[] { btnExaminar, btnInspeccionar, btnCerrar, btnInicializar, btnPlantilla, btnGuardarGitignore, btnPrimerCommit })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                boton.ForeColor = ForeColor;
            }
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog { Description = "Selecciona la carpeta del proyecto", SelectedPath = txtCarpeta.Text };
            if (dialogo.ShowDialog(this) == DialogResult.OK) txtCarpeta.Text = dialogo.SelectedPath;
        }

        private void txtCarpeta_TextChanged(object sender, EventArgs e)
        {
            if (!usoReal) return;
            txtResultado.Clear();
            txtGitignore.Clear();
            btnPrimerCommit.Enabled = false;
            btnInicializar.Enabled = false;
            btnGuardarGitignore.Enabled = false;
        }

        private async void btnInspeccionar_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            inspeccion = fuente;
            btnInspeccionar.Enabled = false; btnExaminar.Enabled = false; txtCarpeta.Enabled = false;
            btnPrimerCommit.Enabled = false;
            btnInicializar.Enabled = false; btnGuardarGitignore.Enabled = false;
            txtResultado.Text = "Inspeccionando carpeta...";
            try
            {
                var r = await ProyectoLocalGit.InspeccionarAsync(txtCarpeta.Text, fuente.Token);
                if (IsDisposed || Disposing) return;
                btnPrimerCommit.Enabled = r.Tipo == ProyectoLocalGit.Estado.Repositorio;
                btnInicializar.Enabled = r.Tipo == ProyectoLocalGit.Estado.SinGit;
                btnGuardarGitignore.Enabled = (r.Tipo == ProyectoLocalGit.Estado.SinGit || r.Tipo == ProyectoLocalGit.Estado.Repositorio) && !File.Exists(Path.Combine(r.Carpeta, ".gitignore")) && !Directory.Exists(Path.Combine(r.Carpeta, ".gitignore"));
                txtResultado.Text = $"Carpeta: {r.Carpeta}\r\nEstado: {r.Detalle}\r\nRaíz Git: {Valor(r.Raiz)}\r\nRama: {Valor(r.Rama)}\r\nRemotos (nombres):\r\n{Valor(r.Remotos)}";
            }
            catch (OperationCanceledException) { if (!IsDisposed && !Disposing) txtResultado.Text = "Inspección cancelada o tiempo agotado."; }
            catch (Exception ex) { if (!IsDisposed && !Disposing) txtResultado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message); }
            finally
            {
                inspeccion = null;
                if (!IsDisposed && !Disposing) { btnInspeccionar.Enabled = true; btnExaminar.Enabled = true; txtCarpeta.Enabled = true; }
            }
        }

        private void btnPlantilla_Click(object sender, EventArgs e)
        {
            if (!usoReal || cboPlantilla.SelectedItem == null) return;
            if (txtGitignore.TextLength > 0 && MessageBox.Show(this, "¿Sustituir el texto de la vista previa?", "Plantilla", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            txtGitignore.Text = PreparacionProyectoGit.Plantilla(cboPlantilla.SelectedItem.ToString()).Replace("\n", Environment.NewLine);
        }

        private async void btnInicializar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, $"¿Inicializar Git en {txtCarpeta.Text} con rama {txtRama.Text}? No se realizará commit ni push.", "Inicializar Git", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await EjecutarCambio(async token => { await PreparacionProyectoGit.InicializarAsync(txtCarpeta.Text, txtRama.Text, token); });
        }

        private async void btnGuardarGitignore_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, $"¿Crear .gitignore en {txtCarpeta.Text}? No se reemplazará un archivo existente.", "Crear .gitignore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await EjecutarCambio(token => PreparacionProyectoGit.CrearGitignoreAsync(txtCarpeta.Text, txtGitignore.Text, token));
        }

        private async System.Threading.Tasks.Task EjecutarCambio(Func<CancellationToken, System.Threading.Tasks.Task> accion)
        {
            if (!usoReal || inspeccion != null) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            inspeccion = fuente;
            btnPrimerCommit.Enabled = false;
            btnInicializar.Enabled = false; btnGuardarGitignore.Enabled = false;
            btnExaminar.Enabled = false; btnInspeccionar.Enabled = false; txtCarpeta.Enabled = false;
            try
            {
                await accion(fuente.Token);
                if (!IsDisposed && !Disposing) MessageBox.Show(this, "Operación local completada.", "Preparación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing) MessageBox.Show(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message) + "\r\nInspecciona el estado antes de repetir la operación.", "Preparación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                inspeccion = null;
                if (!IsDisposed && !Disposing) { btnExaminar.Enabled = true; btnInspeccionar.Enabled = true; txtCarpeta.Enabled = true; btnInspeccionar_Click(this, EventArgs.Empty); }
            }
        }

        private void btnPrimerCommit_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null) return;
            using var dialogo = new FrmPrimerCommitProyecto(txtCarpeta.Text, temaOscuro);
            dialogo.ShowDialog(this);
            btnInspeccionar_Click(this, EventArgs.Empty);
        }

        private static string Valor(string texto) => string.IsNullOrWhiteSpace(texto) ? "—" : texto;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel) inspeccion?.Cancel();
        }
    }
}
