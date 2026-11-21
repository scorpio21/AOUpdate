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
    public partial class FrmGestionJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new();
        private readonly CancellationToken tokenCierre;
        private bool trabajando;
        private bool cerrando;

        public FrmGestionJira() : this("", "AO-1", "", "", true) { }

        public FrmGestionJira(string sitio, string clave, string correo, string token, bool modoOscuro)
        {
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            tokenCierre = cierre.Token;
            InitializeComponent();
            Icon = IconosAplicacion.GestionJira;
            Text = "Gestionar Jira — " + clave;
            lblTitulo.Text = "⚙  GESTIONAR JIRA  ·  " + clave;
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
