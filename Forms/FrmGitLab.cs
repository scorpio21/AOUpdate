using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmGitLab : Form
    {
        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        private CancellationTokenSource operacion;
        private readonly List<GitLabApi.Proyecto> proyectos = new();

        public FrmGitLab(bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            AplicarTema(modoOscuro);
            TemaControlesOscuro.Aplicar(this, modoOscuro);
        }

        private void AplicarTema(bool oscuro)
        {
            BackColor = oscuro ? Color.FromArgb(30, 30, 32) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(25, 40, 55);
            foreach (Control l in new Control[] { layout, cabecera, acciones, lblTitulo, lblServidor, lblToken,
                lblNombre, lblEstado, chkPrivado })
            { l.BackColor = BackColor; l.ForeColor = ForeColor; }
            foreach (TextBox t in new[] { txtServidor, txtToken, txtNombre })
            { t.BackColor = oscuro ? Color.FromArgb(44, 44, 48) : Color.White; t.ForeColor = ForeColor; }
            lvProyectos.BackColor = oscuro ? Color.FromArgb(44, 44, 48) : Color.White;
            lvProyectos.ForeColor = ForeColor;
            foreach (Button b in new[] { btnListar, btnCrear, btnCopiarUrl, btnCancelarOperacion, btnCerrar })
            {
                b.UseVisualStyleBackColor = false; b.FlatStyle = FlatStyle.Flat;
                b.BackColor = oscuro ? Color.FromArgb(62, 64, 72) : Color.FromArgb(229, 235, 243);
                b.ForeColor = ForeColor;
            }
        }

        private async Task OperarAsync(Func<CancellationToken, Task> tarea)
        {
            if (operacion != null) return;
            operacion = new CancellationTokenSource();
            btnListar.Enabled = btnCrear.Enabled = false;
            btnCancelarOperacion.Enabled = true;
            try { await tarea(operacion.Token); }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada. Puede que el servidor haya recibido la solicitud."; }
            catch (Exception ex) when (ex is ArgumentException or FormatException or HttpRequestException or TaskCanceledException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "GitLab", MessageBoxButtons.OK, MessageBoxIcon.Warning); lblEstado.Text = "Error consultando GitLab."; }
            finally
            {
                operacion.Dispose(); operacion = null;
                btnListar.Enabled = btnCrear.Enabled = true;
                btnCancelarOperacion.Enabled = false;
            }
        }

        private async void btnListar_Click(object sender, EventArgs e)
        {
            await OperarAsync(async ct =>
            {
                lblEstado.Text = "Consultando proyectos GitLab...";
                var lista = await GitLabApi.ListarAsync(http, txtServidor.Text, txtToken.Text, ct);
                proyectos.Clear(); proyectos.AddRange(lista);
                lvProyectos.BeginUpdate();
                try
                {
                    lvProyectos.Items.Clear();
                    for (int i = 0; i < proyectos.Count; i++)
                    {
                        var p = proyectos[i];
                        var item = new ListViewItem(p.Nombre) { Tag = i };
                        item.SubItems.Add(p.Ruta); item.SubItems.Add(p.Visibilidad);
                        lvProyectos.Items.Add(item);
                    }
                }
                finally { lvProyectos.EndUpdate(); }
                ColumnasAdaptables.Actualizar(lvProyectos, columnaRelleno: 1);
                lblEstado.Text = $"{lista.Count} proyectos encontrados (máximo 500).";
            });
        }

        private async void btnCrear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                FrmDialogoTematico.Mostrar(this, "Escribe el nombre del proyecto.", "GitLab"); return;
            }
            if (FrmDialogoTematico.Mostrar(this, "¿Crear un proyecto nuevo en GitLab? No se publicarán archivos locales.",
                "Crear proyecto GitLab", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            await OperarAsync(async ct =>
            {
                lblEstado.Text = "Creando proyecto en GitLab...";
                var proyecto = await GitLabApi.CrearAsync(http, txtServidor.Text, txtToken.Text,
                    txtNombre.Text, chkPrivado.Checked, ct);
                proyectos.Add(proyecto);
                var item = new ListViewItem(proyecto.Nombre) { Tag = proyectos.Count - 1 };
                item.SubItems.Add(proyecto.Ruta); item.SubItems.Add(proyecto.Visibilidad);
                lvProyectos.Items.Add(item);
                ColumnasAdaptables.Actualizar(lvProyectos, columnaRelleno: 1);
                item.Selected = true; item.EnsureVisible();
                lblEstado.Text = "Proyecto creado: " + proyecto.Ruta + ". Copia su URL para configurar Git.";
            });
        }

        private void btnCopiarUrl_Click(object sender, EventArgs e)
        {
            if (lvProyectos.SelectedItems.Count == 0) return;
            if (lvProyectos.SelectedItems[0].Tag is not int indice || indice < 0 || indice >= proyectos.Count) return;
            var url = proyectos[indice].UrlGit;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
                !string.IsNullOrEmpty(uri.UserInfo))
            { FrmDialogoTematico.Mostrar(this, "GitLab no devolvió una URL HTTPS de clonación válida.", "GitLab"); return; }
            Clipboard.SetText(url);
            lblEstado.Text = "URL Git copiada al portapapeles (sin token).";
        }

        private void btnCancelarOperacion_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (operacion != null) { FrmDialogoTematico.Mostrar(this, "Cancela primero la operación activa."); return; }
            Close();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (operacion != null) { e.Cancel = true; operacion.Cancel(); }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            txtToken.Clear(); http.Dispose(); base.OnFormClosed(e);
        }
    }
}
