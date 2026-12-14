using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Listado paginado de incidencias Jira, con filtros y accesos a las acciones existentes.</summary>
    public partial class FrmIncidenciasJira : Form
    {
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(25) };
        private readonly string sitio, correo, token;
        private readonly bool modoOscuro;
        private readonly List<string> historial = new();
        private JiraIssueSearch.Filtros filtrosActuales = new("", "", "Todos", "", "");
        private int pagina;
        private string siguiente;
        private bool cargando, cerrando;
        private CancellationTokenSource cancelacion;

        public FrmIncidenciasJira() : this("", "", "", "", true) { }

        public FrmIncidenciasJira(string sitio, string correo, string token, string proyecto, bool modoOscuro)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.sitio = sitio; this.correo = correo; this.token = token; this.modoOscuro = modoOscuro;
            txtProyecto.Text = proyecto;
            Icon = IconosAplicacion.IncidenciasJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnBuscar, "primary");
            JiraModernUI.EstilizarBoton(btnGestionar, "success");
            JiraModernUI.EstilizarBoton(btnCrear, "primary");
            var oscuro = JiraModernUI.Campo;
            tabla.BackgroundColor = oscuro;
            tabla.GridColor = JiraModernUI.Borde;
            tabla.DefaultCellStyle.BackColor = oscuro;
            tabla.DefaultCellStyle.ForeColor = JiraModernUI.Texto;
            tabla.DefaultCellStyle.SelectionBackColor = JiraModernUI.Azul;
            tabla.DefaultCellStyle.SelectionForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = JiraModernUI.Panel;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = JiraModernUI.Texto;
            tabla.RowTemplate.Height = 31;
            btnBuscar.Click += async (_, _) => await IniciarBusquedaAsync();
            btnLimpiar.Click += (_, _) => { txtEstado.Clear(); txtEtiqueta.Clear(); txtTexto.Clear(); cmbAsignado.SelectedIndex = 0; };
            btnAnterior.Click += async (_, _) => { if (pagina > 0) { pagina--; await CargarAsync(); } };
            btnSiguiente.Click += async (_, _) => { if (!string.IsNullOrEmpty(siguiente)) { if (pagina < historial.Count) historial[pagina] = siguiente; else historial.Add(siguiente); pagina++; await CargarAsync(); } };
            btnCrear.Click += async (_, _) =>
            {
                using var ventana = new FrmCrearJira(sitio, correo, token, txtProyecto.Text);
                if (ReviewNavigation.Mostrar(this, ventana) == DialogResult.OK)
                {
                    // Refresca la búsqueda para que aparezca la nueva incidencia.
                    await IniciarBusquedaAsync();
                    var clave = ventana.ClaveCreada;
                    foreach (DataGridViewRow fila in tabla.Rows)
                        if (string.Equals(fila.Cells[0].Value as string, clave, StringComparison.OrdinalIgnoreCase))
                        { fila.Selected = true; tabla.CurrentCell = fila.Cells[0]; break; }
                }
            };
            btnConsultar.Click += async (_, _) => await MostrarSeleccionadoAsync(CrearDetalle, true);
            btnGestionar.Click += async (_, _) => await MostrarSeleccionadoAsync(clave => new FrmGestionJira(sitio, clave, correo, token, modoOscuro), true);
            btnComentarios.Click += (_, _) => MostrarSeleccionado(clave => new FrmComentariosJira(sitio, clave, correo, token, modoOscuro));
            btnAbrir.Click += (_, _) =>
            {
                var clave = ClaveSeleccionada();
                if (clave == null) return;
                try { Process.Start(new ProcessStartInfo(JiraIssueLookup.CrearUrlNavegador(sitio, clave).AbsoluteUri) { UseShellExecute = true }); }
                catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or System.IO.IOException)
                { FrmDialogoTematico.Mostrar(this, "No se pudo abrir Jira.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            tabla.SelectionChanged += (_, _) => ActualizarBotones();
            tabla.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0 && e.ColumnIndex >= 0) await MostrarSeleccionadoAsync(CrearDetalle, true); };
            FormClosing += (_, _) => { cerrando = true; cancelacion?.Cancel(); };
            FormClosed += (_, _) => http.Dispose();
            ActualizarBotones();
        }

        private FrmDetalleJira CrearDetalle(string clave) => new FrmDetalleJira(sitio, clave, correo, token, modoOscuro);

        private string ClaveSeleccionada() => tabla.SelectedRows.Count > 0 ? tabla.SelectedRows[0].Cells[0].Value as string : null;
        private async Task MostrarSeleccionadoAsync(Func<string, Form> crear, bool refrescar)
        {
            if (cargando || cerrando) return;
            var clave = ClaveSeleccionada();
            if (clave == null) return;
            using (var ventana = crear(clave))
                ReviewNavigation.Mostrar(this, ventana);
            if (!refrescar || cerrando || IsDisposed) return;
            // Conserva los filtros y la página actual; no reinicia la búsqueda.
            await CargarAsync();
            if (cerrando || IsDisposed) return;
            foreach (DataGridViewRow fila in tabla.Rows)
                if (string.Equals(fila.Cells[0].Value as string, clave, StringComparison.OrdinalIgnoreCase))
                { fila.Selected = true; tabla.CurrentCell = fila.Cells[0]; break; }
        }

        private void MostrarSeleccionado(Func<string, Form> crear)
        {
            var clave = ClaveSeleccionada();
            if (clave == null) return;
            using var ventana = crear(clave);
            ReviewNavigation.Mostrar(this, ventana);
        }

        private void ActualizarBotones()
        {
            var seleccionado = ClaveSeleccionada() != null;
            btnConsultar.Enabled = seleccionado && !cargando;
            btnGestionar.Enabled = seleccionado && !cargando;
            btnComentarios.Enabled = seleccionado && !cargando;
            btnAbrir.Enabled = seleccionado && !cargando;
            btnAnterior.Enabled = !cargando && pagina > 0;
            btnSiguiente.Enabled = !cargando && !string.IsNullOrEmpty(siguiente);
            btnBuscar.Enabled = !cargando;
            btnCrear.Enabled = !cargando;
        }

        private async Task IniciarBusquedaAsync()
        {
            filtrosActuales = new JiraIssueSearch.Filtros(txtProyecto.Text, txtEstado.Text,
                cmbAsignado.SelectedItem?.ToString() ?? "Todos", txtEtiqueta.Text, txtTexto.Text);
            try { JiraIssueSearch.CuerpoBusqueda(filtrosActuales); }
            catch (ArgumentException ex) { lblEstadoBusqueda.Text = ex.Message; return; }
            historial.Clear(); pagina = 0; siguiente = null;
            await CargarAsync();
        }

        private async Task CargarAsync()
        {
            if (cargando) return;
            using var cts = new CancellationTokenSource();
            cancelacion = cts; cargando = true; ActualizarBotones();
            lblEstadoBusqueda.Text = "Buscando incidencias en Jira...";
            try
            {
                var tokenPagina = pagina == 0 ? null : historial[pagina - 1];
                var resultado = await JiraIssueSearch.BuscarAsync(http, sitio, correo, token, filtrosActuales, tokenPagina, cts.Token);
                if (cerrando || IsDisposed) return;
                tabla.Rows.Clear();
                foreach (var i in resultado.Incidencias)
                    tabla.Rows.Add(i.Clave, i.Resumen, i.Estado, i.Asignado, i.Prioridad, i.Etiquetas, i.Actualizado);
                ColumnasAdaptables.Actualizar(tabla, columnaRelleno: 1);
                siguiente = resultado.EsUltima ? null : resultado.SiguienteToken;
                lblEstadoBusqueda.Text = $"Página {pagina + 1} · {resultado.Incidencias.Count} incidencias mostradas" +
                    (siguiente == null ? " · Última página" : " · Hay más resultados");
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or JsonException)
            { if (!cerrando && !IsDisposed) lblEstadoBusqueda.Text = ex.Message; }
            finally
            {
                if (ReferenceEquals(cancelacion, cts)) cancelacion = null;
                cargando = false;
                if (!cerrando && !IsDisposed) ActualizarBotones();
            }
        }
    }
}
