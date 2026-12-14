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
        private string prioridadActualId;

        public FrmGestionJira() : this("", "AO-1", "", "", true) { }

        public FrmGestionJira(string sitio, string clave, string correo, string token, bool modoOscuro)
        {
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            tokenCierre = cierre.Token;
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            Icon = IconosAplicacion.GestionJira;
            Text = "Gestionar Jira — " + clave;
            lblTitulo.Text = "⚙  GESTIONAR JIRA  ·  " + clave;
            cboTransiciones.DisplayMember = "Nombre";
            cboPrioridades.DisplayMember = "Nombre";
            cboPrioridades.SelectedIndexChanged += (_, _) => ActualizarBotonPrioridad();
            btnPrioridad.Click += async (_, _) => await CambiarPrioridad();
            cboTransiciones.SelectedIndexChanged += (_, _) => btnEstado.Enabled = !trabajando && cboTransiciones.SelectedItem != null;
            lstUsuarios.SelectedIndexChanged += (_, _) => btnAsignar.Enabled = !trabajando && lstUsuarios.SelectedItem is JiraIssueManagement.Usuario;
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
            JiraModernUI.EstilizarBoton(btnPrioridad, "primary");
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
            btnAsignar.Enabled = !valor && lstUsuarios.SelectedItem is JiraIssueManagement.Usuario;
            ActualizarBotonPrioridad();
        }

        private void ActualizarBotonPrioridad()
        {
            btnPrioridad.Enabled = !trabajando && !cerrando &&
                cboPrioridades.SelectedItem is JiraIssueManagement.Prioridad item &&
                item.Id != prioridadActualId;
        }

        private async Task CambiarPrioridad()
        {
            if (cboPrioridades.SelectedItem is not JiraIssueManagement.Prioridad elegida ||
                elegida.Id == prioridadActualId || trabajando || cerrando) return;
            if (!JiraModernUI.Confirmar(this, "Cambiar prioridad · Jira",
                "¿Cambiar la prioridad de " + clave + " a '" + elegida.Nombre + "'?")) return;
            bool guardada = false;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.GuardarPrioridadAsync(http, sitio, clave, correo, token,
                    elegida.Id, tokenCierre);
                guardada = true;
            });
            if (guardada && !cerrando && !IsDisposed)
            {
                await Actualizar();
                FrmDialogoTematico.Mostrar(this, "Prioridad actualizada en Jira.", "Jira");
            }
        }

        private async Task Ejecutar(Func<Task> accion)
        {
            if (trabajando || cerrando) return;
            Bloquear(true);
            try { await accion(); }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or FormatException or System.Text.Json.JsonException)
            {
                if (!cerrando && !IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message, "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { if (!cerrando && !IsDisposed) Bloquear(false); }
        }

        private Task Actualizar() => Ejecutar(async () =>
        {
            var datos = await JiraIssueManagement.ConsultarDatosAsync(http, sitio, clave, correo, token, tokenCierre);
            var opciones = await JiraIssueManagement.ConsultarTransicionesAsync(http, sitio, clave, correo, token, tokenCierre);
            var etiquetas = await JiraIssueManagement.ConsultarEtiquetasAsync(http, sitio, clave, correo, token, tokenCierre);
            JiraIssueManagement.Prioridad prioridad = null;
            System.Collections.Generic.IReadOnlyList<JiraIssueManagement.Prioridad> prioridades =
                Array.Empty<JiraIssueManagement.Prioridad>();
            bool prioridadDisponible = true;
            try
            {
                prioridad = await JiraIssueManagement.ConsultarPrioridadActualAsync(http, sitio, clave, correo, token, tokenCierre);
                prioridades = await JiraIssueManagement.ConsultarPrioridadesAsync(http, sitio, correo, token, tokenCierre);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("(403)") ||
                                                       ex.Message.Contains("(404)") ||
                                                       ex.Message.Contains("(400)"))
            {
                // La configuración/permisos de Jira pueden ocultar la prioridad;
                // el resto de funciones de Gestión debe seguir disponible.
                prioridadDisponible = false;
            }
            if (cerrando || IsDisposed) return;
            string asignado = string.IsNullOrWhiteSpace(datos.Asignado) ? "(sin asignar)" : datos.Asignado;
            string etiquetasActuales = etiquetas.Count == 0 ? "(sin etiquetas)" : string.Join(", ", etiquetas);
            lblDatos.Text = "Estado actual: " + datos.Estado + "   ·   Prioridad: " + (prioridad?.Nombre ?? "(sin prioridad)") +
                "\nAsignado: " + asignado + "\nEtiquetas actuales: " + etiquetasActuales;
            prioridadActualId = prioridad?.Id;
            lblPrioridadTitulo.Text = prioridadDisponible
                ? "CAMBIAR PRIORIDAD  ·  Actual: " + (prioridad?.Nombre ?? "(sin prioridad)")
                : "PRIORIDAD  ·  No disponible para este proyecto o usuario";
            cboPrioridades.Items.Clear();
            foreach (var item in prioridades) cboPrioridades.Items.Add(item);
            if (prioridad != null)
            {
                for (int i = 0; i < cboPrioridades.Items.Count; i++)
                    if (cboPrioridades.Items[i] is JiraIssueManagement.Prioridad item && item.Id == prioridad.Id)
                    { cboPrioridades.SelectedIndex = i; break; }
            }
            ActualizarBotonPrioridad();
            lblEstadoTitulo.Text = "CAMBIAR ESTADO  ·  Actual: " + datos.Estado;
            lblUsuariosTitulo.Text = "BUSCAR Y ASIGNAR USUARIOS  ·  Actual: " + asignado;
            lblEtiquetasTitulo.Text = "GESTIONAR ETIQUETAS  ·  " + etiquetas.Count + " actual(es)";
            txtEtiquetas.Text = string.Join(", ", etiquetas);
            // Esta lista contiene resultados de búsqueda, no el responsable actual.
            lstUsuarios.Items.Clear();
            lstUsuarios.Items.Add("Escribe un nombre y pulsa «Buscar usuarios».");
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
                if (!cerrando && !IsDisposed) FrmDialogoTematico.Mostrar(this, "Estado actualizado en Jira.", "Jira");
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
                FrmDialogoTematico.Mostrar(this, ex.Message, "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!JiraModernUI.Confirmar(this, "Guardar etiquetas · Jira", "¿Reemplazar las etiquetas de " + clave + " por las indicadas? Un campo vacío quitará todas.")) return;
            await Ejecutar(async () =>
            {
                await JiraIssueManagement.GuardarEtiquetasAsync(http, sitio, clave, correo, token, texto, tokenCierre);
                if (!cerrando && !IsDisposed) FrmDialogoTematico.Mostrar(this, "Etiquetas actualizadas en Jira.", "Jira");
            });
            await Actualizar();
        }

        private Task Buscar() => Ejecutar(async () =>
        {
            var lista = await JiraIssueManagement.BuscarAsignablesAsync(http, sitio, clave, correo, token, txtBuscar.Text, tokenCierre);
            if (cerrando || IsDisposed) return;
            lstUsuarios.Items.Clear();
            foreach (var usuario in lista) lstUsuarios.Items.Add(usuario);
            if (lista.Count == 0) lstUsuarios.Items.Add("No se encontraron usuarios asignables.");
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
                if (!cerrando && !IsDisposed) FrmDialogoTematico.Mostrar(this, "Asignación actualizada en Jira.", "Jira");
            });
            await Actualizar();
        }
    }
}
