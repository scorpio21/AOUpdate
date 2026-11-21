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
            Icon = IconosAplicacion.GestionJira;
            ClientSize = new Size(790, 760);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(690, 675);
            ShowInTaskbar = false;

            var contenedor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 14),
                ColumnCount = 1, RowCount = 5
            };
            contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 53));

            var cabecera = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
            cabecera.Controls.Add(JiraModernUI.Encabezado("⚙  GESTIONAR JIRA  ·  " + clave), 0, 0);
            cabecera.Controls.Add(lblDatos, 0, 1);
            contenedor.Controls.Add(cabecera, 0, 0);

            var estadoCard = CrearCard("CAMBIAR ESTADO", 3);
            var estadoLinea = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            estadoLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            estadoLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163));
            estadoLinea.Controls.Add(cboTransiciones, 0, 0);
            estadoLinea.Controls.Add(btnEstado, 1, 0);
            btnEstado.Text = "↻  Cambiar estado";
            btnEstado.Dock = DockStyle.Fill;
            estadoCard.Controls.Add(estadoLinea, 0, 1);
            contenedor.Controls.Add(estadoCard, 0, 1);

            var usuariosCard = CrearCard("BUSCAR Y ASIGNAR USUARIOS", 4);
            var buscarLinea = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            buscarLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            buscarLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 161));
            buscarLinea.Controls.Add(txtBuscar, 0, 0);
            buscarLinea.Controls.Add(btnBuscar, 1, 0);
            btnBuscar.Text = "⌕  Buscar usuarios";
            btnBuscar.Dock = DockStyle.Fill;
            usuariosCard.Controls.Add(buscarLinea, 0, 1);
            usuariosCard.Controls.Add(lstUsuarios, 0, 2);
            var usuarioAcciones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnAsignar.Width = 180;
            btnAsignar.Text = "✓  Asignar seleccionado";
            btnQuitar.Width = 150;
            btnQuitar.Text = "−  Quitar asignado";
            usuarioAcciones.Controls.Add(btnQuitar);
            usuarioAcciones.Controls.Add(btnAsignar);
            usuariosCard.Controls.Add(usuarioAcciones, 0, 3);
            contenedor.Controls.Add(usuariosCard, 0, 2);

            var etiquetasCard = CrearCard("GESTIONAR ETIQUETAS", 3);
            var etiquetaLinea = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            etiquetaLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            etiquetaLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172));
            etiquetaLinea.Controls.Add(txtEtiquetas, 0, 0);
            etiquetaLinea.Controls.Add(btnEtiquetas, 1, 0);
            btnEtiquetas.Dock = DockStyle.Fill;
            btnEtiquetas.Text = "✓  Guardar etiquetas";
            etiquetasCard.Controls.Add(etiquetaLinea, 0, 1);
            etiquetasCard.Controls.Add(new Label
            {
                Text = "Separa las etiquetas con comas. Dejar vacío elimina todas.",
                Dock = DockStyle.Fill, Tag = "muted", TextAlign = ContentAlignment.MiddleLeft
            }, 0, 2);
            contenedor.Controls.Add(etiquetasCard, 0, 3);

            var pie = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var btnCerrar = new Button { Text = "✕  Cerrar", Width = 120, DialogResult = DialogResult.Cancel };
            pie.Controls.Add(btnCerrar);
            contenedor.Controls.Add(pie, 0, 4);
            Controls.Add(contenedor);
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
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnEstado, "primary");
            JiraModernUI.EstilizarBoton(btnBuscar, "primary");
            JiraModernUI.EstilizarBoton(btnAsignar, "success");
            JiraModernUI.EstilizarBoton(btnQuitar, "danger");
            JiraModernUI.EstilizarBoton(btnEtiquetas, "success");

        }

        private static TableLayoutPanel CrearCard(string titulo, int filas)
        {
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Tag = "card", Padding = new Padding(15, 6, 15, 10),
                ColumnCount = 1, RowCount = filas, Margin = new Padding(0, 0, 0, 10)
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            if (filas == 4)
            {
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
                card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            }
            else
            {
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
                if (filas == 3) card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            }
            card.Controls.Add(JiraModernUI.Encabezado(titulo), 0, 0);
            return card;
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
            if (!JiraModernUI.Confirmar(this, "Cambiar estado · Jira", "¿Aplicar transición '" + seleccion.Nombre + "' a " + clave + "?")) return;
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
            if (!JiraModernUI.Confirmar(this, "Guardar etiquetas · Jira", "¿Reemplazar las etiquetas de " + clave + " por las indicadas? Un campo vacío quitará todas.")) return;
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
            if (!JiraModernUI.Confirmar(this, "Asignación · Jira", "¿Deseas " + texto + " en " + clave + "?", quitar)) return;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.AsignarAsync(http, sitio, clave, correo, token, usuario?.CuentaId, tokenCierre);
                if (!cerrando && !IsDisposed) MessageBox.Show(this, "Asignación actualizada en Jira.", "Jira");
            });
            await Actualizar();
        }
    }
}
