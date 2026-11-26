using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Text;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Visor de resultados; los controles y eventos se definen en el diseñador.</summary>
    public partial class FrmAnalizadorCodigo : Form
    {
        private IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
        private bool analizando;
        private CorreccionCodigo.VistaPrevia ultimaCorreccion;
        private string ultimaCopia;
        private string carpetaAnalizada = string.Empty;
        private CancellationTokenSource cancelacionAnalisis;
        private readonly bool modoOscuroActual;
        private readonly string carpetaInicial;
        private bool interfazInicializada;
        private readonly bool ejecutarInterfaz;
        private bool resultadosValidos;

        // Constructor sin argumentos necesario para el diseñador de Visual Studio.
        public FrmAnalizadorCodigo()
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            carpetaInicial = string.Empty;
        }

        public FrmAnalizadorCodigo(string carpeta, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            modoOscuroActual = modoOscuro;
            ejecutarInterfaz = true;
            carpetaInicial = carpeta ?? string.Empty;
        }

        // El diseñador usa el constructor vacío; no debe ejecutar la configuración de uso.
        protected override void OnLoad(EventArgs e)
        {
            if (ejecutarInterfaz && !interfazInicializada && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                InicializarInterfaz();
                interfazInicializada = true;
                AjustarColumnaDescripcion();
                ActualizarAcciones();
            }
            base.OnLoad(e);
        }

        private void InicializarInterfaz()
        {
            // Dibujo y ajustes exclusivos de ejecución: el diseñador usa controles nativos.
            listaHallazgos.DrawColumnHeader += listaHallazgos_DrawColumnHeader;
            listaHallazgos.DrawItem += listaHallazgos_DrawItem;
            listaHallazgos.DrawSubItem += listaHallazgos_DrawSubItem;
            listaHallazgos.SizeChanged += listaHallazgos_SizeChanged;
            cboRegla.DrawItem += cboRegla_DrawItem;
            cboGravedad.DrawItem += cboRegla_DrawItem;
            btnCancelar.Paint += botonDeshabilitado_Paint;
            btnCopiar.Paint += botonDeshabilitado_Paint;
            btnRecomendacion.Paint += botonDeshabilitado_Paint;
            btnCorregir.Paint += botonDeshabilitado_Paint;
            btnAbrir.Paint += botonDeshabilitado_Paint;
            btnRestaurar.Paint += botonDeshabilitado_Paint;
            listaHallazgos.HideSelection = false;
            listaHallazgos.OwnerDraw = true;
            cboRegla.DrawMode = DrawMode.OwnerDrawFixed;
            cboGravedad.DrawMode = DrawMode.OwnerDrawFixed;
            Icon = IconosAplicacion.Principal;
            txtCarpeta.Text = carpetaInicial;
            cboRegla.Items.AddRange(new object[] { "Todas", "ESPACIOS_FINALES", "LINEA_LARGA", "BLOQUE_DUPLICADO", "COMPLEJIDAD_ALTA", "JSON_INVALIDO", "XML_INVALIDO", "PHP_SINTAXIS", "JS_SINTAXIS", "CS_SINTAXIS", "CS_DUPLICADO" });
            cboRegla.SelectedIndex = 0;
            cboGravedad.Items.AddRange(new object[] { "Todas", "Error", "Advertencia", "Información" });
            cboGravedad.SelectedIndex = 0;
            var preferencias = PreferenciasAnalizador.Cargar(RutaPreferencias());
            numLimite.Value = preferencias.Limite;
            numUmbral.Value = preferencias.Umbral;
            chkExcluirDesigner.Checked = preferencias.ExcluirDesigner;
            chkLinterCSharp.Checked = preferencias.CSharp;
            chkLinterPhp.Checked = preferencias.Php;
            chkLinterJs.Checked = preferencias.Js;
            chkEstiloJson.Checked = preferencias.EstiloJson;
            AplicarTema(modoOscuroActual);
            AjustarColumnaDescripcion();
        }

        private void AplicarTema(bool oscuro)
        {
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            cboRegla.TemaOscuro = oscuro;
            cboGravedad.TemaOscuro = oscuro;
            foreach (Control control in new Control[] { layoutPrincipal, panelCarpeta, panelAcciones, panelFiltros, panelResultado, lblCarpeta, lblRegla, lblEstado, chkLinterPhp, chkLinterJs, chkLinterCSharp, chkEstiloJson, panelOpciones, panelProgreso, panelCorrecciones, lblLimite, lblGravedad, lblUmbral, chkExcluirDesigner })
            { control.BackColor = fondo; control.ForeColor = texto; }
            foreach (Control control in new Control[] { txtCarpeta, cboRegla, listaHallazgos, numLimite, cboGravedad, numUmbral })
            { control.BackColor = panel; control.ForeColor = texto; }
            foreach (Button boton in new[] { btnExaminar, btnAnalizar, btnCopiar, btnCerrar, btnCancelar, btnExportar, btnResumen, btnRecomendacion, btnCorregir, btnAbrir, btnRestaurar })
            { boton.FlatStyle = FlatStyle.Flat; boton.UseVisualStyleBackColor = false;
              boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
              boton.ForeColor = texto; }
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }

        private void AjustarColumnaDescripcion()
        {
            if (!interfazInicializada || !modoOscuroActual) return;
            // Mantiene el ancho mínimo y ocupa la zona libre de la cabecera al ampliar la ventana.
            int disponible = listaHallazgos.ClientSize.Width - colArchivo.Width - colLinea.Width - colRegla.Width - colGravedad.Width;
            int ancho = Math.Max(365, disponible);
            if (colDescripcion.Width != ancho) colDescripcion.Width = ancho;
        }

        private void listaHallazgos_SizeChanged(object sender, EventArgs e) => AjustarColumnaDescripcion();

        private void botonDeshabilitado_Paint(object sender, PaintEventArgs e)
        {
            if (!modoOscuroActual || sender is not Button boton || boton.Enabled) return;
            var interior = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            using var fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, interior);
            TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, interior,
                Color.FromArgb(174, 181, 193), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void listaHallazgos_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            if (!modoOscuroActual) { e.DrawDefault = true; return; }
            using var fondo = new SolidBrush(Color.FromArgb(58, 65, 78));
            e.Graphics.FillRectangle(fondo, e.Bounds);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, listaHallazgos.Font,
                Rectangle.Inflate(e.Bounds, -5, 0), listaHallazgos.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            using var borde = new Pen(Color.FromArgb(85, 91, 102));
            e.Graphics.DrawLine(borde, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom);
        }

        private void listaHallazgos_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            if (listaHallazgos.View != View.Details) e.DrawDefault = true;
        }

        private void listaHallazgos_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void cboRegla_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox combo || e.Index < 0 || e.Index >= combo.Items.Count) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            var fondo = seleccionado ? SystemColors.Highlight : combo.BackColor;
            var texto = seleccionado ? SystemColors.HighlightText : combo.ForeColor;
            using var brocha = new SolidBrush(fondo);
            e.Graphics.FillRectangle(brocha, e.Bounds);
            TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font,
                e.Bounds, texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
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
            var comprobarCSharp = chkLinterCSharp.Checked;
            var estiloJson = chkEstiloJson.Checked;
            if (!Directory.Exists(carpeta))
            {
                MessageBox.Show(this, "Selecciona una carpeta válida.", "Análisis de código", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            resultadosValidos = false;
            carpetaAnalizada = Path.GetFullPath(carpeta);
            analizando = true;
            var limite = (int)numLimite.Value;
            var umbral = (int)numUmbral.Value;
            var excluirDesigner = chkExcluirDesigner.Checked;
            numUmbral.Enabled = false; chkExcluirDesigner.Enabled = false;
            using var fuente = new CancellationTokenSource();
            cancelacionAnalisis = fuente;
            var token = fuente.Token;
            numLimite.Enabled = false; btnCancelar.Enabled = true;
            btnExportar.Enabled = false; btnResumen.Enabled = false;
            barraProgreso.Style = ProgressBarStyle.Marquee;
            barraProgreso.MarqueeAnimationSpeed = 25;
            IProgress<int> Progreso(string fase) => new Progress<int>(cantidad =>
            {
                if (!IsDisposed && !Disposing && analizando && cancelacionAnalisis == fuente && !token.IsCancellationRequested)
                    lblEstado.Text = $"{fase}: {cantidad} archivos...";
            });
            btnAnalizar.Enabled = false; btnExaminar.Enabled = false;
            txtCarpeta.Enabled = false; chkLinterPhp.Enabled = false; chkLinterJs.Enabled = false; chkLinterCSharp.Enabled = false; chkEstiloJson.Enabled = false; lblEstado.Text = "Analizando archivos locales...";
            hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
            MostrarResultados();
            try
            {
                var progresoBasico = Progreso("Análisis básico");
                var resumen = await Task.Run(() => AnalizadorCodigoBasico.AnalizarDirectorio(carpeta, maxArchivos: limite, estiloJson: estiloJson, cancelacion: token, progreso: progresoBasico, umbralComplejidad: umbral, excluirDesigner: excluirDesigner), token);
                LinterCSharpRoslyn.Resultado csharp = null;
                if (comprobarCSharp)
                {
                    if (IsDisposed || Disposing) return;
                    lblEstado.Text = "Comprobando sintaxis C# (Roslyn)...";
                    csharp = await LinterCSharpRoslyn.AnalizarAsync(carpeta, token, limite, Progreso("C#"), excluirDesigner);
                }
                LinterPhpExterno.Resultado php = null;
                if (comprobarPhp)
                {
                    if (IsDisposed || Disposing) return;
                    lblEstado.Text = "Comprobando sintaxis PHP (php -l)...";
                    var progresoPhp = Progreso("PHP");
                    php = await Task.Run(() => LinterPhpExterno.AnalizarAsync(carpeta, token, limite, progresoPhp), token);
                }
                LinterJavaScriptExterno.Resultado js = null;
                if (comprobarJs)
                {
                    if (IsDisposed || Disposing) return;
                    lblEstado.Text = "Comprobando sintaxis JavaScript (node --check)...";
                    var progresoJs = Progreso("JavaScript");
                    js = await Task.Run(() => LinterJavaScriptExterno.AnalizarAsync(carpeta, token, limite, progresoJs), token);
                }
                if (IsDisposed || Disposing) return;
                token.ThrowIfCancellationRequested();
                hallazgos = resumen.Hallazgos
                    .Concat(php?.Hallazgos ?? Array.Empty<AnalizadorCodigoBasico.Hallazgo>())
                    .Concat(js?.Hallazgos ?? Array.Empty<AnalizadorCodigoBasico.Hallazgo>())
                    .Concat(csharp?.Hallazgos ?? Array.Empty<AnalizadorCodigoBasico.Hallazgo>())
                    .ToArray();
                resultadosValidos = true;
                MostrarResultados();
                btnExportar.Enabled = true; btnResumen.Enabled = true;
                lblEstado.Text = $"{resumen.ArchivosAnalizados} archivos · {hallazgos.Count} hallazgos" +
                    (limite > 0 && resumen.ArchivosAnalizados == limite ? " · Tope básico alcanzado" : string.Empty) +
                    (php is null ? string.Empty : $" · PHP: {php.ArchivosComprobados} archivos") +
                    (js is null ? string.Empty : $" · JS: {js.ArchivosComprobados} archivos") +
                    (csharp is null ? string.Empty : $" · C#: {csharp.ArchivosComprobados} archivos") +
                    (string.IsNullOrWhiteSpace(php?.Aviso) ? string.Empty : $" · {php.Aviso}") +
                    (string.IsNullOrWhiteSpace(js?.Aviso) ? string.Empty : $" · {js.Aviso}") +
                    (string.IsNullOrWhiteSpace(csharp?.Aviso) ? string.Empty : $" · {csharp.Aviso}");
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing) lblEstado.Text = "Análisis cancelado; no se muestran resultados parciales.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                if (IsDisposed || Disposing) return;
                lblEstado.Text = "No se pudo completar el análisis.";
                MessageBox.Show(this, ex.Message, "Error al analizar código", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                cancelacionAnalisis = null;
                if (!IsDisposed && !Disposing)
                {
                    analizando = false; btnAnalizar.Enabled = true;
                    ActualizarAcciones();
                    numLimite.Enabled = true; numUmbral.Enabled = true; chkExcluirDesigner.Enabled = true; btnCancelar.Enabled = false;
                    barraProgreso.Style = ProgressBarStyle.Blocks; barraProgreso.Value = 0;
                    btnExaminar.Enabled = true; txtCarpeta.Enabled = true; chkLinterPhp.Enabled = true; chkLinterJs.Enabled = true; chkLinterCSharp.Enabled = true; chkEstiloJson.Enabled = true;
                }
            }
        }

        private void OpcionesAnalisis_Changed(object sender, EventArgs e)
        {
            if (!interfazInicializada || analizando || !resultadosValidos) return;
            resultadosValidos = false;
            hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
            btnExportar.Enabled = false;
            btnResumen.Enabled = false;
            MostrarResultados();
            lblEstado.Text = "Opciones modificadas. Pulsa Analizar para actualizar los resultados.";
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
                    var gravedad = cboGravedad.SelectedItem?.ToString();
                    if (gravedad != null && gravedad != "Todas" && gravedad != CorreccionCodigo.Gravedad(hallazgo.Regla)) continue;
                    var item = new ListViewItem(hallazgo.Archivo);
                    item.SubItems.Add(hallazgo.Linea.ToString());
                    item.SubItems.Add(hallazgo.Regla);
                    item.SubItems.Add(CorreccionCodigo.Gravedad(hallazgo.Regla));
                    item.SubItems.Add(hallazgo.Descripcion);
                    item.Tag = hallazgo;
                    listaHallazgos.Items.Add(item);
                }
            }
            finally { listaHallazgos.EndUpdate(); }
            AjustarColumnaDescripcion();
            ActualizarAcciones();
        }

        private void cboRegla_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (interfazInicializada) MostrarResultados();
        }
        private void listaHallazgos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (interfazInicializada) ActualizarAcciones();
        }

        private AnalizadorCodigoBasico.Hallazgo HallazgoIndividual() => listaHallazgos.SelectedItems.Count == 1
            ? listaHallazgos.SelectedItems[0].Tag as AnalizadorCodigoBasico.Hallazgo : null;

        private void ActualizarAcciones()
        {
            var h = HallazgoIndividual();
            btnCopiar.Enabled = listaHallazgos.SelectedItems.Count > 0;
            btnRecomendacion.Enabled = !analizando && h != null;
            var seleccion = SeleccionCorregible();
            btnCorregir.Enabled = !analizando && seleccion.Length > 0;
            btnAbrir.Enabled = !analizando && h != null;
            btnRestaurar.Enabled = !analizando && ultimaCorreccion != null;
        }

        private AnalizadorCodigoBasico.Hallazgo[] SeleccionCorregible()
        {
            var items = listaHallazgos.SelectedItems.Cast<ListViewItem>()
                .Select(i => (AnalizadorCodigoBasico.Hallazgo)i.Tag).ToArray();
            return items.Length > 0 && items.Length <= 100 && items.All(CorreccionCodigo.Admite) &&
                items.All(i => string.Equals(i.Archivo, items[0].Archivo, StringComparison.OrdinalIgnoreCase))
                ? items : Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
        }

        private void btnRecomendacion_Click(object sender, EventArgs e)
        {
            var h = HallazgoIndividual();
            if (h == null) return;
            MessageBox.Show(this, $"{h.Archivo}:{h.Linea} · {CorreccionCodigo.Gravedad(h.Regla)}\n\n{h.Descripcion}\n\n{CorreccionCodigo.Recomendacion(h.Regla)}",
                "Recomendación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCorregir_Click(object sender, EventArgs e)
        {
            var seleccion = SeleccionCorregible();
            if (analizando || seleccion.Length == 0) return;
            try
            {
                var h = seleccion[0];
                var previa = seleccion.Length == 1 ? CorreccionCodigo.Preparar(carpetaAnalizada, h) :
                    CorreccionCodigo.PrepararMultiple(carpetaAnalizada, seleccion);
                using var dialogo = new FrmVistaPreviaCorreccion(h.Archivo, seleccion.Length == 1 ? h.Linea : 0, previa, modoOscuroActual);
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                ultimaCopia = CorreccionCodigo.Aplicar(previa);
                ultimaCorreccion = previa;
                MessageBox.Show(this, $"Corrección aplicada. Copia de seguridad:\n{ultimaCopia}", "Corrección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReanalizarCarpeta();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or System.Text.Json.JsonException)
            { MessageBox.Show(this, ex.Message, "No se pudo corregir", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void ReanalizarCarpeta()
        {
            resultadosValidos = false;
            hallazgos = Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
            MostrarResultados();
            btnExportar.Enabled = false; btnResumen.Enabled = false;
            txtCarpeta.Text = carpetaAnalizada;
            btnAnalizar_Click(this, EventArgs.Empty);
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            if (analizando || ultimaCorreccion == null) return;
            if (MessageBox.Show(this, $"¿Restaurar la última corrección de {ultimaCorreccion.Relativa}?", "Restaurar copia", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                var copiaActual = CorreccionCodigo.Restaurar(ultimaCorreccion, ultimaCopia);
                var raiz = ultimaCorreccion.Raiz;
                ultimaCorreccion = null; ultimaCopia = null;
                MessageBox.Show(this, $"Archivo restaurado. Copia del estado anterior:\n{copiaActual}", "Restaurar copia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                carpetaAnalizada = raiz;
                ReanalizarCarpeta();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
            { MessageBox.Show(this, ex.Message, "No se pudo restaurar", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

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
            if (analizando || listaHallazgos.SelectedItems.Count != 1) return;
            if (listaHallazgos.SelectedItems[0].Tag is not AnalizadorCodigoBasico.Hallazgo hallazgo) return;
            try
            {
                var ruta = RutaHallazgoCodigo.Resolver(carpetaAnalizada, hallazgo.Archivo);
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cancelacionAnalisis?.Cancel();
            btnCancelar.Enabled = false;
            lblEstado.Text = "Cancelando análisis...";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            cancelacionAnalisis?.Cancel();
            base.OnFormClosing(e);
            if (!e.Cancel && interfazInicializada)
                PreferenciasAnalizador.Guardar(RutaPreferencias(), new PreferenciasAnalizador((int)numLimite.Value,
                    (int)numUmbral.Value, chkExcluirDesigner.Checked, chkLinterCSharp.Checked,
                    chkLinterPhp.Checked, chkLinterJs.Checked, chkEstiloJson.Checked));
        }

        private static string RutaPreferencias() => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "analizador.json");

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (!resultadosValidos || analizando) return;
            MessageBox.Show(this, hallazgos.Count == 0 ? "Sin hallazgos." : AnalizadorCodigoBasico.ResumirHallazgos(hallazgos), "Resumen por regla", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (!resultadosValidos || analizando) return;
            using var dialogo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "analisis-codigo.csv" };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try { File.WriteAllText(dialogo.FileName, AnalizadorCodigoBasico.ExportarCsv(hallazgos), new UTF8Encoding(true)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { MessageBox.Show(this, ex.Message, "Error al exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
