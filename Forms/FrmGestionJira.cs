using AOUpdate.Core;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Gestión manual y confirmada de transiciones y responsables Jira Cloud.</summary>
    public sealed class FrmGestionJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new();
        private readonly CancellationToken tokenCierre;
        private readonly Label lblDatos = new() { Dock = DockStyle.Fill, AutoSize = false, Text = "Cargando Jira..." };
        private readonly ComboBox cboTransiciones = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtBuscar = new() { Dock = DockStyle.Fill, PlaceholderText = "Nombre o correo Atlassian" };
        private readonly TextBox txtEtiquetas = new() { Dock = DockStyle.Fill, PlaceholderText = "etiqueta1, etiqueta2" };
        private readonly Button btnEtiquetas = new() { Text = "Guardar etiquetas", Width = 135 };
        private readonly ListBox lstUsuarios = new() { Dock = DockStyle.Fill, DisplayMember = "Nombre" };
        private readonly Button btnEstado = new() { Text = "Cambiar estado", Width = 132, Enabled = false };
        private readonly Button btnBuscar = new() { Text = "Buscar usuarios", Width = 132 };
        private readonly Button btnAsignar = new() { Text = "Asignar seleccionado", Width = 150, Enabled = false };
        private readonly Button btnQuitar = new() { Text = "Quitar asignado", Width = 115 };
        private bool trabajando;
        private bool cerrando;

        public FrmGestionJira(string sitio, string clave, string correo, string token, bool modoOscuro)
        {
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            tokenCierre = cierre.Token;
            Text = "Gestionar Jira — " + clave;
            ClientSize = new Size(610, 520);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(580, 490);
            ShowInTaskbar = false;
            var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 8 };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            tabla.Controls.Add(lblDatos, 0, 0); tabla.SetColumnSpan(lblDatos, 2);
            tabla.Controls.Add(new Label { Text = "Transición disponible:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            tabla.Controls.Add(cboTransiciones, 1, 1);
            var panelEstado = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            panelEstado.Controls.Add(btnEstado); tabla.Controls.Add(panelEstado, 0, 2); tabla.SetColumnSpan(panelEstado, 2);
            tabla.Controls.Add(txtBuscar, 0, 3); tabla.SetColumnSpan(txtBuscar, 2);
            tabla.Controls.Add(lstUsuarios, 0, 4); tabla.SetColumnSpan(lstUsuarios, 2);
            var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var btnCerrar = new Button { Text = "Cerrar", Width = 80, DialogResult = DialogResult.Cancel };
            acciones.Controls.Add(btnCerrar); acciones.Controls.Add(btnQuitar); acciones.Controls.Add(btnAsignar); acciones.Controls.Add(btnBuscar);
            tabla.Controls.Add(acciones, 0, 5); tabla.SetColumnSpan(acciones, 2);
            tabla.Controls.Add(new Label { Text = "Etiquetas (separadas por comas):", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 6);
            tabla.Controls.Add(txtEtiquetas, 1, 6);
            var panelEtiquetas = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            panelEtiquetas.Controls.Add(btnEtiquetas);
            tabla.Controls.Add(panelEtiquetas, 0, 7); tabla.SetColumnSpan(panelEtiquetas, 2);
            Controls.Add(tabla);
            CancelButton = btnCerrar;
            cboTransiciones.DisplayMember = "Nombre";
            cboTransiciones.SelectedIndexChanged += (_, _) => btnEstado.Enabled = !trabajando && cboTransiciones.SelectedItem != null;
            lstUsuarios.SelectedIndexChanged += (_, _) => btnAsignar.Enabled = !trabajando && lstUsuarios.SelectedItem != null;
            btnEstado.Click += async (_, _) => await CambiarEstado();
            btnBuscar.Click += async (_, _) => await Buscar();
            btnAsignar.Click += async (_, _) => await Asignar(false);
            btnQuitar.Click += async (_, _) => await Asignar(true);
            btnEtiquetas.Click += async (_, _) => await GuardarEtiquetas();
            Shown += async (_, _) => await Actualizar();
            FormClosing += (_, _) => { cerrando = true; cierre.Cancel(); };
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
            if (modoOscuro)
            {
                BackColor = Color.FromArgb(30, 30, 30); ForeColor = Color.WhiteSmoke;
                txtBuscar.BackColor = txtEtiquetas.BackColor = lstUsuarios.BackColor = cboTransiciones.BackColor = Color.FromArgb(45, 45, 48);
                txtBuscar.ForeColor = txtEtiquetas.ForeColor = lstUsuarios.ForeColor = cboTransiciones.ForeColor = Color.WhiteSmoke;
            }
        }

        private void Bloquear(bool valor)
        {
            trabajando = valor;
            btnEstado.Enabled = !valor && cboTransiciones.SelectedItem != null;
            btnBuscar.Enabled = btnQuitar.Enabled = btnEtiquetas.Enabled = !valor;
            btnAsignar.Enabled = !valor && lstUsuarios.SelectedItem != null;
        }

        private async Task Ejecutar(Func<Task> accion)
        {
            if (trabajando || cerrando) return;
            Bloquear(true);
            try { await accion(); }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or FormatException or System.Text.Json.JsonException)
            {
                if (!cerrando && !IsDisposed) MessageBox.Show(this, ex.Message, "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { if (!cerrando && !IsDisposed) Bloquear(false); }
        }

        private Task Actualizar() => Ejecutar(async () =>
        {
            var datos = await JiraIssueManagement.ConsultarDatosAsync(http, sitio, clave, correo, token, tokenCierre);
            var opciones = await JiraIssueManagement.ConsultarTransicionesAsync(http, sitio, clave, correo, token, tokenCierre);
            var etiquetas = await JiraIssueManagement.ConsultarEtiquetasAsync(http, sitio, clave, correo, token, tokenCierre);
            if (cerrando || IsDisposed) return;
            lblDatos.Text = "Estado actual: " + datos.Estado + "\nAsignado: " + (string.IsNullOrEmpty(datos.Asignado) ? "(sin asignar)" : datos.Asignado);
            txtEtiquetas.Text = string.Join(", ", etiquetas);
            cboTransiciones.Items.Clear();
            foreach (var item in opciones) cboTransiciones.Items.Add(item);
            if (opciones.Count > 0) cboTransiciones.SelectedIndex = 0;
        });

        private async Task CambiarEstado()
        {
            if (cboTransiciones.SelectedItem is not JiraIssueManagement.Transicion seleccion) return;
            if (MessageBox.Show(this, "¿Aplicar transición '" + seleccion.Nombre + "' a " + clave + "?", "Jira",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.CambiarEstadoAsync(http, sitio, clave, correo, token, seleccion.Id, tokenCierre);
                if (!cerrando && !IsDisposed) MessageBox.Show(this, "Estado actualizado en Jira.", "Jira");
            });
            await Actualizar();
        }

        private async Task GuardarEtiquetas()
        {
            if (trabajando || cerrando) return;
            string texto = txtEtiquetas.Text;
            try { JiraIssueManagement.NormalizarEtiquetas(texto); }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this,
                "¿Reemplazar las etiquetas de " + clave + " por las indicadas? Un campo vacío quitará todas.",
                "Jira", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.GuardarEtiquetasAsync(http, sitio, clave, correo, token, texto, tokenCierre);
                if (!cerrando && !IsDisposed) MessageBox.Show(this, "Etiquetas actualizadas en Jira.", "Jira");
            });
            await Actualizar();
        }

        private Task Buscar() => Ejecutar(async () =>
        {
            var lista = await JiraIssueManagement.BuscarAsignablesAsync(http, sitio, clave, correo, token, txtBuscar.Text, tokenCierre);
            if (cerrando || IsDisposed) return;
            lstUsuarios.Items.Clear();
            foreach (var usuario in lista) lstUsuarios.Items.Add(usuario);
        });

        private async Task Asignar(bool quitar)
        {
            var usuario = quitar ? null : lstUsuarios.SelectedItem as JiraIssueManagement.Usuario;
            if (!quitar && usuario == null) return;
            var texto = quitar ? "quitar la asignación" : "asignar a " + usuario!.Nombre;
            if (MessageBox.Show(this, "¿Deseas " + texto + " en " + clave + "?", "Jira",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.AsignarAsync(http, sitio, clave, correo, token, usuario?.CuentaId, tokenCierre);
                if (!cerrando && !IsDisposed) MessageBox.Show(this, "Asignación actualizada en Jira.", "Jira");
            });
            await Actualizar();
        }
    }
}
