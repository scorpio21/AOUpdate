using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmGestorIconos : Form
    {
        internal sealed record Destino(string Id, string Nombre, string Grupo, Image Original);

        private readonly List<Destino> destinos = new();
        private readonly Dictionary<string, string> opciones = new();
        private readonly Dictionary<string, string> opcionesGuardadas = new();
        private Bitmap muestraReducida;
        private readonly Dictionary<string, Bitmap> catalogo = new();
        private string ruta;
        private bool cargando;
        private bool ajustandoColumnas;
        private bool temaOscuro;

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        private void ConfigurarAspecto(bool oscuro)
        {
            temaOscuro = oscuro;
            lista.OwnerDraw = oscuro && !SystemInformation.HighContrast;
            lista.DrawColumnHeader += (_, e) =>
            {
                using var fondo = new SolidBrush(Color.FromArgb(59, 68, 82));
                e.Graphics.FillRectangle(fondo, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, lista.Font,
                    Rectangle.Inflate(e.Bounds, -5, 0), lista.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                using var borde = new Pen(Color.FromArgb(85, 91, 102));
                e.Graphics.DrawLine(borde, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom);
            };
            lista.DrawItem += (_, e) => { if (lista.View != View.Details) e.DrawDefault = true; };
            lista.DrawSubItem += DibujarCeldaOscura;
            foreach (var control in new Control[] { lista, listaCatalogo, lstGrupos })
            {
                control.HandleCreated += (_, _) => AplicarTemaNativo(control);
                if (control.IsHandleCreated) AplicarTemaNativo(control);
            }
            AjustarColumnas(this, EventArgs.Empty);
        }

        private void DibujarCeldaOscura(object sender, DrawListViewSubItemEventArgs e)
        {
            if (!temaOscuro || SystemInformation.HighContrast)
            {
                e.DrawDefault = true;
                return;
            }

            // No delegar el texto al tema nativo: puede usar negro al pasar el ratón.
            if (e.Item == null || e.SubItem == null) return;
            var fondo = e.Item.Selected ? Color.FromArgb(42, 76, 112) : lista.BackColor;
            using var pincel = new SolidBrush(fondo);
            e.Graphics.FillRectangle(pincel, e.Bounds);

            var texto = e.Bounds;
            texto.X += 5;
            texto.Width = Math.Max(0, texto.Width - 10);
            if (e.ColumnIndex == 0)
            {
                var imagenesLista = lista.SmallImageList;
                int indice = imagenesLista != null && !string.IsNullOrEmpty(e.Item.ImageKey)
                    ? imagenesLista.Images.IndexOfKey(e.Item.ImageKey)
                    : e.Item.ImageIndex;
                if (imagenesLista != null && indice >= 0 && indice < imagenesLista.Images.Count)
                {
                    var tamano = imagenesLista.ImageSize;
                    int y = e.Bounds.Top + (e.Bounds.Height - tamano.Height) / 2;
                    var rectIcono = new Rectangle(texto.X, y, tamano.Width, tamano.Height);
                    using var icono = imagenesLista.Images[indice];
                    e.Graphics.DrawImage(icono, rectIcono);
                }
                if (imagenesLista != null)
                {
                    int espacio = imagenesLista.ImageSize.Width + 3;
                    texto.X += espacio;
                    texto.Width = Math.Max(0, texto.Width - espacio);
                }
            }
            if (texto.Width > 0)
                TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lista.Font, texto,
                    Color.WhiteSmoke, TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (e.Item.Focused && lista.Focused && e.ColumnIndex == lista.Columns.Count - 1)
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Color.WhiteSmoke, fondo);
        }

        private void AplicarTemaNativo(Control control)
        {
            // Windows puede ignorar el tema oscuro nativo según su versión y configuración.
            if (temaOscuro && !SystemInformation.HighContrast)
                SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        }

        private void AjustarColumnas(object sender, EventArgs e)
        {
            if (ruta == null || cargando || ajustandoColumnas) return;
            if (ReferenceEquals(sender, lista)) { ColumnasAdaptables.Reajustar(lista); return; }
            ajustandoColumnas = true;
            try { ColumnasAdaptables.Actualizar(lista, columnaRelleno: 0); }
            finally { ajustandoColumnas = false; }
        }

        internal static Icon IconoRecurso(string clave)
        {
            try
            {
                if (clave == null || !(IconosImportados.EsClave(clave) || DestinosIconos.CatalogoBotones.ContainsKey(clave) ||
                    (clave.StartsWith("Icono", StringComparison.Ordinal) && clave.EndsWith("Ventana", StringComparison.Ordinal))))
                    return null;
                byte[] datos = IconosImportados.EsClave(clave) ? IconosImportados.Leer(IconosImportados.Carpeta, clave) : Properties.Resources.ResourceManager.GetObject(clave) as byte[];
                if (datos == null) return null;
                using var ms = new MemoryStream(datos);
                using var ico = new Icon(ms);
                return (Icon)ico.Clone();
            }
            catch (Exception ex) when (ex is ArgumentException or ExternalException or IOException or UnauthorizedAccessException or OutOfMemoryException)
            {
                return null;
            }
        }

        internal static Bitmap ImagenRecurso(string clave)
        {
            using var icono = IconoRecurso(clave);
            if (icono == null) return null;
            using var grande = new Icon(icono, 48, 48);
            return grande.ToBitmap();
        }

        public FrmGestorIconos()
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
        }

        internal FrmGestorIconos(IEnumerable<Destino> elementos, string archivo, bool oscuro) : this()
        {
            ruta = archivo;
            destinos.AddRange(elementos.OrderBy(d => d.Grupo).ThenBy(d => d.Nombre));
            foreach (var par in PreferenciasIconos.Cargar(ruta))
            {
                opciones[par.Key] = par.Value;
                opcionesGuardadas[par.Key] = par.Value;
            }

            CargarCatalogo();
            CargarGrupos();
            AplicarTema(this, oscuro);
            ConfigurarAspecto(oscuro);
            ConfigurarBotonesGestor(oscuro);
            TemaControlesOscuro.AplicarNativos(this, oscuro);
            lblEstado.Text = "Selecciona una ubicación y luego un icono del catálogo.";
            if (lstGrupos.Items.Count > 0)
                lstGrupos.SelectedIndex = 0;
            Refrescar();
        }

        private void ConfigurarBotonesGestor(bool oscuro)
        {
            var acciones = new (Button Boton, string Ayuda)[]
            {
                (btnImportar, "Importa uno o varios iconos PNG o ICO al catálogo."),
                (btnExportar, "Exporta los iconos seleccionados en formato ICO o PNG."),
                (btnTodos, "Selecciona todos los iconos del catálogo para exportarlos."),
                (btnNinguno, "Quita la selección del catálogo sin eliminar iconos."),
                (btnCambiar, "Asigna el icono seleccionado a la ubicación actual. El cambio queda pendiente de aplicar."),
                (btnRestaurar, "Recupera el icono predeterminado de la ubicación seleccionada. No guarda todavía."),
                (btnRestablecer, "Restablece todos los destinos disponibles previa confirmación. No elimina iconos importados."),
                (btnAplicar, "Guarda las preferencias de iconos y cierra el gestor."),
                (btnCerrar, "Cierra el gestor. Si hay cambios pendientes, solicita confirmación.")
            };
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            foreach (var (boton, texto) in acciones)
            {
                ayuda.SetToolTip(boton, texto);
                boton.AccessibleDescription = texto;
            }
            // Las muestras conservan su imagen dinámica; no son destinos de acciones.
            foreach (var boton in acciones.Select(a => a.Boton).Concat(new[] { muestraMenu, muestraBoton }))
            {
                if (SystemInformation.HighContrast)
                {
                    boton.BackColor = SystemColors.Control;
                    boton.ForeColor = SystemColors.ControlText;
                    boton.FlatAppearance.BorderColor = SystemColors.ControlText;
                }
                TemaConfiguracion.AplicarFormaBoton(boton,
                    SystemInformation.HighContrast ? SystemColors.Highlight : boton.FlatAppearance.MouseOverBackColor,
                    SystemInformation.HighContrast ? SystemColors.Highlight : boton.FlatAppearance.MouseDownBackColor);
            }
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(ruta));
            // El diseñador conserva sus controles; la distribución se adapta en ejecución.
            Load += (_, _) => InicializarDistribucionGestor();
        }

        private void InicializarDistribucionGestor()
        {
            var area = Screen.FromControl(this).WorkingArea;
            int Escala(int px) => Math.Max(1, (int)Math.Round(px * Font.Height / 20.0));
            // No forzar una ventana mayor que la pantalla al abrir.
            int marcoX = Width - ClientSize.Width, marcoY = Height - ClientSize.Height;
            MinimumSize = new Size(Math.Min(area.Width, Escala(1045) + marcoX),
                Math.Min(area.Height, Escala(715) + marcoY));
            Size = new Size(Math.Min(area.Width, Math.Max(Width, Escala(1320) + marcoX)),
                Math.Min(area.Height, Math.Max(Height, Escala(820) + marcoY)));
            Location = new Point(area.Left + (area.Width - Width) / 2,
                area.Top + (area.Height - Height) / 2);
            foreach (Control control in Controls)
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAplicar.Text = "Guardar y cerrar";
            lblVistaAyuda.Text = "Ejemplos de apariencia";
            lblCatalogo.Text = "Catálogo de iconos";
            foreach (var boton in new[] { muestraMenu, muestraBoton })
                boton.AutoEllipsis = true;
            lista.ShowItemToolTips = true;
            listaCatalogo.ShowItemToolTips = true;
            SizeChanged += (_, _) => DistribuirBotonesCatalogo();
            DistribuirBotonesCatalogo();
        }

        private void DistribuirBotonesCatalogo()
        {
            if (WindowState == FormWindowState.Minimized) return;
            int E(int px) => Math.Max(1, (int)Math.Round(px * Font.Height / 20.0));
            int margen = E(20), gap = E(16), alto = E(38), separacion = E(6);
            int ancho = ClientSize.Width - 2 * margen;
            int izquierda = E(185), derecha = Math.Max(E(300), Math.Min(E(400), ancho * 33 / 100));
            int centro = ancho - izquierda - derecha - 2 * gap;
            if (centro < E(250)) return;
            int xc = margen + izquierda + gap, x = xc + centro + gap;
            int superior = E(100), pie = ClientSize.Height - margen - alto;
            int estado = pie - E(54), inferior = estado - gap;
            int y = superior;
            SuspendLayout();
            try
            {
                lblTitulo.SetBounds(margen, E(14), ancho, E(36));
                lblSubtitulo.SetBounds(margen, E(55), ancho, E(32));
                lblGrupos.SetBounds(margen, superior, izquierda, E(24));
                lstGrupos.SetBounds(margen, superior + E(28), izquierda, Math.Max(1, inferior - superior - E(28)));
                lblBuscar.SetBounds(xc, superior, centro, E(24));
                txtBuscar.SetBounds(xc, superior + E(28), centro, txtBuscar.Height);
                lblElementos.SetBounds(xc, txtBuscar.Bottom + E(10), centro, E(24));
                lista.SetBounds(xc, lblElementos.Bottom + E(4), centro, Math.Max(1, inferior - lblElementos.Bottom - E(4)));

                lblVista.SetBounds(x, y, derecha, E(24));
                y += E(28);
                int mini = E(58);
                vista.SetBounds(x + derecha - mini, y, mini, mini);
                lblDestino.SetBounds(x, y, derecha - mini - gap, E(36));
                lblVistaAyuda.SetBounds(x, y + E(37), derecha - mini - gap, E(22));
                y += mini + E(6);
                int mitad = (derecha - separacion) / 2;
                muestraMenu.SetBounds(x, y, mitad, E(32));
                muestraBoton.SetBounds(x + mitad + separacion, y, derecha - mitad - separacion, E(32));
                y += E(38);
                panelVentana.SetBounds(x, y, derecha, E(40));
                vistaVentana.SetBounds(E(8), E(5), E(30), E(30));
                lblVentana.SetBounds(E(44), E(4), derecha - E(52), E(32));
                y += E(48);
                lblCatalogo.SetBounds(x, y, derecha, E(24));
                y += E(27);
                btnImportar.SetBounds(x, y, mitad, E(32));
                btnExportar.SetBounds(x + mitad + separacion, y, derecha - mitad - separacion, E(32));
                y += E(32) + separacion;
                btnTodos.SetBounds(x, y, mitad, E(32));
                btnNinguno.SetBounds(x + mitad + separacion, y, derecha - mitad - separacion, E(32));
                int arriba = y + E(32) + separacion;
                listaCatalogo.SetBounds(x, arriba, derecha, Math.Max(1, inferior - arriba));
                listaCatalogo.TileSize = new Size(Math.Max(1, derecha - E(24)), E(34));

                lblEstado.SetBounds(margen, estado, ancho, E(48));
                btnRestablecer.SetBounds(margen, pie, izquierda, alto);
                int cerrar = E(108), guardar = E(170), restaurar = E(120), cambiar = E(160);
                int fin = ClientSize.Width - margen;
                btnCerrar.SetBounds(fin - cerrar, pie, cerrar, alto);
                btnAplicar.SetBounds(btnCerrar.Left - separacion - guardar, pie, guardar, alto);
                btnRestaurar.SetBounds(btnAplicar.Left - gap - restaurar, pie, restaurar, alto);
                btnCambiar.SetBounds(btnRestaurar.Left - separacion - cambiar, pie, cambiar, alto);
            }
            finally { ResumeLayout(false); }
        }

        private void CargarCatalogo()
        {
            imagenesCatalogo.Images.Clear();
            listaCatalogo.Items.Clear();

            // Mostrar primero los recursos nuevos y evitar entradas duplicadas.
            var claves = new[]
            {
                "IconoBtnComprobar",
                "IconoBtnImportarIcono",
                "IconoBtnCorregirCodigo",
                "IconoBitbucketVentana",
                "IconoConfiguracionVentana",
                "IconoAnalizadorCodigoVentana",
                "IconoVisorCodigoVentana",
                "IconoGestorIconosVentana",
                "IconoAcercaDeVentana",
                "IconoBtnCambiarRama",
                "IconoBtnCommitPush",
                "IconoBtnAgregarRepositorio",
                "IconoBtnQuitarRepositorio",
                "IconoBtnDescartarCambios",
            }.Concat(new[]
            {
                "IconoPrincipalVentana",
                "IconoCommitPushVentana",
                "IconoGestionIssuesVentana",
                "IconoSelectorIssuesVentana",
                "IconoComentariosIssueVentana",
                "IconoAuditoriaGitVentana",
                "IconoConsultaJiraVentana",
                "IconoDetalleJiraVentana",
                "IconoEditarJiraVentana",
                "IconoCrearJiraVentana",
                "IconoIncidenciasJiraVentana",
                "IconoGestionJiraVentana",
                "IconoAdjuntosJiraVentana",
                "IconoComentariosJiraVentana",
                "IconoConfirmacionJiraVentana",
                "IconoPublicarProyectoVentana",
                "IconoPrimerCommitProyectoVentana",
                "IconoRemotoGitHubVentana",
                "IconoComplementosVentana",
                "IconoEditorTemaVentana",
                "IconoActualizacionesVentana",
                "IconoDiferenciasVentana",
                "IconoStashVentana",
                "IconoTagsVentana",
                "IconoEstadisticasVentana",
                "IconoConflictosVentana",
                "IconoGitLabVentana",
                "IconoSolicitudesRevisionVentana",
                "IconoConsolaVentana",
                "IconoDetalleRevisionVentana",
                "IconoErrorGitVentana",
                "IconoPublicarRevisionVentana",
                "IconoSelectorRamaVentana",
                "IconoVistaPreviaCorreccionVentana",
                "IconoGraficoCommitsVentana",
            }).Concat(DestinosIconos.CatalogoBotones.Keys).Distinct(StringComparer.Ordinal);
            foreach (string clave in IconosImportados.Enumerar(IconosImportados.Carpeta).Concat(claves))
            {
                var imagen = ImagenRecurso(clave);
                if (imagen == null) continue;
                catalogo[clave] = imagen;
                imagenesCatalogo.Images.Add(clave, imagen);
                listaCatalogo.Items.Add(new ListViewItem(NombreIcono(clave), clave) { ToolTipText = NombreIcono(clave) });
            }
        }

        private void CargarGrupos()
        {
            lstGrupos.Items.Clear();
            lstGrupos.Items.Add("Todas las ubicaciones");
            foreach (string grupo in destinos.Select(d => d.Grupo).Distinct().OrderBy(g => g))
                lstGrupos.Items.Add(grupo);
        }

        private static string NombreIcono(string clave) => IconosImportados.EsClave(clave) ? IconosImportados.Nombre(clave) : DestinosIconos.CatalogoBotones.TryGetValue(clave, out var nombre) ? nombre : clave.Replace("Icono", string.Empty).Replace("Ventana", string.Empty);

        private static void AplicarTema(Control control, bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(24, 28, 36) : Color.FromArgb(245, 247, 250);
            Color panel = oscuro ? Color.FromArgb(34, 39, 48) : Color.White;
            Color texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(22, 43, 68);
            Color secundario = oscuro ? Color.FromArgb(170, 180, 190) : Color.FromArgb(92, 108, 128);
            Color borde = oscuro ? Color.FromArgb(63, 72, 86) : Color.FromArgb(191, 203, 217);
            Color boton = oscuro ? Color.FromArgb(37, 42, 49) : Color.White;
            Color botonPrimario = Color.FromArgb(15, 108, 189);
            Color botonPrimarioTexto = Color.White;

            control.BackColor = fondo;
            control.ForeColor = texto;

            switch (control)
            {
                case TextBox textBox:
                    textBox.BackColor = panel;
                    textBox.ForeColor = texto;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ListBox listBox:
                    listBox.BackColor = panel;
                    listBox.ForeColor = texto;
                    listBox.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ListView listView:
                    listView.BackColor = panel;
                    listView.ForeColor = texto;
                    break;
                case PictureBox pictureBox:
                    pictureBox.BackColor = panel;
                    break;
                case Panel panelControl:
                    panelControl.BackColor = panel;
                    panelControl.ForeColor = texto;
                    break;
                case Label label:
                    label.ForeColor = texto;
                    break;
                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.UseVisualStyleBackColor = false;
                    button.FlatAppearance.BorderColor = borde;
                    button.FlatAppearance.MouseDownBackColor = oscuro ? Color.FromArgb(72, 84, 101) : Color.FromArgb(203, 220, 241);
                    button.FlatAppearance.MouseOverBackColor = oscuro ? Color.FromArgb(70, 79, 94) : Color.FromArgb(216, 229, 245);
                    button.BackColor = boton;
                    button.ForeColor = texto;
                    break;
            }

            foreach (Control hijo in control.Controls)
                AplicarTema(hijo, oscuro);

            if (control is FrmGestorIconos form)
            {
                form.lblSubtitulo.ForeColor = secundario;
                form.lblVistaAyuda.ForeColor = secundario;
                form.lblEstado.ForeColor = secundario;
                form.btnAplicar.BackColor = botonPrimario;
                form.btnAplicar.ForeColor = botonPrimarioTexto;
                form.btnAplicar.FlatAppearance.BorderColor = botonPrimario;
                form.btnAplicar.FlatAppearance.MouseOverBackColor = ControlPaint.Light(botonPrimario, 0.15f);
                form.btnAplicar.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(botonPrimario, 0.15f);
                form.panelVentana.BackColor = panel;
                form.panelVentana.ForeColor = texto;
                form.muestraMenu.BackColor = panel;
                form.muestraBoton.BackColor = panel;
                form.vista.BackColor = panel;
                form.vistaVentana.BackColor = panel;
                form.lblVentana.BackColor = panel;
            }
        }

        private Destino Seleccion => lista.SelectedItems.Count == 0 ? null : lista.SelectedItems[0].Tag as Destino;
        private string GrupoSeleccionado => lstGrupos.SelectedItem as string;
        private string ClaveCatalogoSeleccionada => listaCatalogo.SelectedItems.Count != 1 ? null : listaCatalogo.SelectedItems[0].ImageKey;

        private void Refrescar()
        {
            if (ruta == null)
                return;

            var idSeleccionado = Seleccion?.Id;
            cargando = true;
            lista.BeginUpdate();
            lista.Items.Clear();
            imagenes.Images.Clear();

            IEnumerable<Destino> consulta = destinos.Where(d =>
                (string.IsNullOrWhiteSpace(GrupoSeleccionado) || GrupoSeleccionado == "Todas las ubicaciones" || d.Grupo == GrupoSeleccionado) &&
                (string.IsNullOrWhiteSpace(txtBuscar.Text) || d.Nombre.Contains(txtBuscar.Text, StringComparison.CurrentCultureIgnoreCase) || d.Grupo.Contains(txtBuscar.Text, StringComparison.CurrentCultureIgnoreCase)));

            foreach (var destino in consulta)
            {
                bool personalizado = opciones.TryGetValue(destino.Id, out var clave) && catalogo.ContainsKey(clave);
                var imagen = personalizado ? catalogo[clave] : destino.Original;
                var item = new ListViewItem(destino.Nombre) { Tag = destino, ToolTipText = destino.Nombre };
                if (imagen != null)
                {
                    string imageKey = destino.Id + ":" + (personalizado ? clave : "predeterminado");
                    imagenes.Images.Add(imageKey, imagen);
                    item.ImageIndex = imagenes.Images.Count - 1;
                }
                item.SubItems.Add(personalizado ? NombreIcono(clave) : "Predeterminado");
                lista.Items.Add(item);
                if (destino.Id == idSeleccionado)
                    item.Selected = true;
            }

            if (lista.SelectedItems.Count == 0 && lista.Items.Count > 0)
                lista.Items[0].Selected = true;

            lista.EndUpdate();
            cargando = false;
            AjustarColumnas(this, EventArgs.Empty);
            MostrarSeleccion();
        }

        private void MostrarSeleccion()
        {
            if (cargando || ruta == null)
                return;

            cargando = true;
            var destino = Seleccion;
            foreach (ListViewItem item in listaCatalogo.Items)
                item.Selected = false;

            string clave = null;
            if (destino != null && !opciones.TryGetValue(destino.Id, out clave))
            {
                var boton = DestinosIconos.BotonesSecundarios.FirstOrDefault(b => b.Id == destino.Id);
                if (boton != null)
                    DestinosIconos.IconosSugeridosPorAccion.TryGetValue(boton.Nombre, out clave);
                else if (destino.Grupo == "Botones principales")
                    DestinosIconos.IconosSugeridosPorAccion.TryGetValue(destino.Nombre, out clave);
            }
            if (clave != null && catalogo.ContainsKey(clave))
            {
                foreach (ListViewItem item in listaCatalogo.Items)
                {
                    if (item.ImageKey == clave)
                    {
                        item.Selected = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }

            lblDestino.Text = destino?.Nombre ?? "Selecciona un elemento";
            btnRestaurar.Enabled = destino != null;
            btnCambiar.Enabled = destino != null && listaCatalogo.SelectedItems.Count == 1;
            cargando = false;
            VistaPrevia();
        }

        private void VistaPrevia()
        {
            if (cargando)
                return;

            var destino = Seleccion;
            string clave = ClaveCatalogoSeleccionada;
            Image imagen = clave != null && catalogo.TryGetValue(clave, out var bmp) ? bmp : destino?.Original;

            vista.Image = imagen;
            vistaVentana.Image = imagen;
            muestraMenu.Image = null;
            muestraBoton.Image = null;
            muestraReducida?.Dispose();
            muestraReducida = imagen == null ? null : new Bitmap(imagen, new Size(16, 16));
            muestraMenu.Image = muestraReducida;
            muestraBoton.Image = muestraReducida;
            muestraMenu.Text = destino == null ? "Elemento de menú" : destino.Nombre.Split('>').Last().Trim();
            muestraBoton.Text = destino == null ? "Botón / acción" : "Botón: " + destino.Nombre.Split('>').Last().Trim();
            lblVentana.Text = destino == null ? "Ventana de ejemplo" : "Ventana: " + destino.Nombre.Split('>').Last().Trim();

            string actual = destino != null && opciones.TryGetValue(destino.Id, out var actualClave) ? NombreIcono(actualClave) : "Predeterminado";
            string candidato = clave != null ? NombreIcono(clave) : actual;
            lblEstado.Text = destino == null
                ? "Selecciona una ubicación y luego un icono del catálogo."
                : $"Actual: {actual}. Vista previa: {candidato}.";

            btnCambiar.Enabled = destino != null && clave != null;
            if (listaCatalogo.SelectedItems.Count > 1)
                lblEstado.Text = $"{listaCatalogo.SelectedItems.Count} iconos seleccionados para exportar. Selecciona solo uno para asignarlo.";
        }

        private void SeleccionarTodos(object sender, EventArgs e) => SeleccionarCatalogo(true);
        private void DeseleccionarTodos(object sender, EventArgs e) => SeleccionarCatalogo(false);
        private void SeleccionarCatalogo(bool seleccion)
        {
            cargando = true;
            try { foreach (ListViewItem item in listaCatalogo.Items) item.Selected = seleccion; }
            finally { cargando = false; }
            VistaPrevia();
        }

        private void ImportarIcono(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog { Title = "Seleccionar uno o varios iconos", Filter = "Imágenes PNG e ICO|*.png;*.ico|PNG|*.png|ICO|*.ico", CheckFileExists = true, Multiselect = true, RestoreDirectory = true };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            int nuevos = 0, omitidos = 0;
            var errores = new List<string>();
            var seleccion = new HashSet<string>();
            foreach (string archivo in dialogo.FileNames)
            {
                try
                {
                    var datos = ConversionIconosImportados.Convertir(archivo);
                    string nombre = Path.GetFileNameWithoutExtension(archivo);
                    var coincidencias = catalogo.Keys.Where(k => string.Equals(NombreIcono(k), nombre, StringComparison.OrdinalIgnoreCase)).ToArray();
                    string igual = coincidencias.FirstOrDefault(k => IconosImportados.EsClave(k) && (IconosImportados.Leer(IconosImportados.Carpeta, k)?.SequenceEqual(datos) ?? false));
                    if (igual != null) { seleccion.Add(igual); omitidos++; continue; }
                    if (coincidencias.Length > 0)
                    {
                        if (FrmDialogoTematico.Mostrar(this, $"Ya existe un icono llamado {nombre}. ¿Importar con otro nombre? (No: omitir)", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) { omitidos++; continue; }
                        nombre = IconosExportacion.NombreDisponible(nombre, n => catalogo.Keys.Any(k => string.Equals(NombreIcono(k), n, StringComparison.OrdinalIgnoreCase)));
                    }
                    string clave = IconosImportados.Guardar(IconosImportados.Carpeta, nombre + ".ico", datos);
                    if (!catalogo.ContainsKey(clave))
                    {
                        var imagen = ImagenRecurso(clave);
                        if (imagen == null) throw new InvalidDataException("Windows no pudo abrir el icono importado.");
                        catalogo.Add(clave, imagen);
                        imagenesCatalogo.Images.Add(clave, imagen);
                        listaCatalogo.Items.Insert(0, new ListViewItem(NombreIcono(clave), clave) { ToolTipText = NombreIcono(clave) });
                        nuevos++;
                    }
                    else omitidos++;
                    seleccion.Add(clave);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or ExternalException or OutOfMemoryException or NotSupportedException)
                { errores.Add(Path.GetFileName(archivo) + ": " + ex.Message); }
            }
            cargando = true;
            try
            {
                foreach (ListViewItem item in listaCatalogo.Items) item.Selected = seleccion.Contains(item.ImageKey);
                if (listaCatalogo.SelectedItems.Count > 0) listaCatalogo.SelectedItems[0].EnsureVisible();
            }
            finally { cargando = false; }
            VistaPrevia();
            ResumenLote("Importados", nuevos, omitidos, errores);
        }

        private void ExportarIconos(object sender, EventArgs e)
        {
            var claves = listaCatalogo.SelectedItems.Cast<ListViewItem>().Select(item => item.ImageKey).ToArray();
            if (claves.Length == 0) { FrmDialogoTematico.Mostrar(this, "Selecciona uno o varios iconos del catálogo.", Text); return; }
            var formato = FrmDialogoTematico.Mostrar(this, "¿Exportar como ICO multirresolución?\nSí: ICO original. No: PNG a partir del ICO. Cancelar: salir.", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (formato == DialogResult.Cancel) return;
            bool png = formato == DialogResult.No;
            using var carpeta = new FolderBrowserDialog { Description = "Selecciona la carpeta de exportación", UseDescriptionForTitle = true };
            if (carpeta.ShowDialog(this) != DialogResult.OK) return;
            int exportados = 0, omitidos = 0;
            var errores = new List<string>();
            foreach (string clave in claves)
            {
                try
                {
                    string nombre = IconosExportacion.NombreSeguro(NombreIcono(clave));
                    string extension = png ? ".png" : ".ico";
                    string archivo = Path.Combine(carpeta.SelectedPath, nombre + extension);
                    bool reemplazar = false;
                    if (File.Exists(archivo))
                    {
                        var respuesta = FrmDialogoTematico.Mostrar(this, $"Ya existe {nombre + extension}.\nSí: reemplazar. No: renombrar. Cancelar: omitir este archivo.", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (respuesta == DialogResult.Cancel) { omitidos++; continue; }
                        reemplazar = respuesta == DialogResult.Yes;
                        if (!reemplazar) archivo = Path.Combine(carpeta.SelectedPath, IconosExportacion.NombreDisponible(nombre, n => File.Exists(Path.Combine(carpeta.SelectedPath, n + extension))) + extension);
                    }
                    byte[] datos = IconosImportados.EsClave(clave) ? IconosImportados.Leer(IconosImportados.Carpeta, clave) : Properties.Resources.ResourceManager.GetObject(clave) as byte[];
                    if (datos == null) throw new InvalidDataException("No se encuentra el recurso original.");
                    if (png)
                    {
                        using var entrada = new MemoryStream(datos);
                        using var icono = new Icon(entrada, 256, 256);
                        using var bitmap = icono.ToBitmap();
                        using var salida = new MemoryStream();
                        bitmap.Save(salida, System.Drawing.Imaging.ImageFormat.Png);
                        datos = salida.ToArray();
                    }
                    IconosExportacion.Escribir(archivo, datos, reemplazar);
                    exportados++;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or ExternalException or OutOfMemoryException or NotSupportedException)
                { errores.Add(NombreIcono(clave) + ": " + ex.Message); }
            }
            ResumenLote("Exportados", exportados, omitidos, errores);
        }

        private void ResumenLote(string accion, int correctos, int omitidos, List<string> errores)
        {
            lblEstado.Text = $"{accion}: {correctos}. Omitidos: {omitidos}. Rechazados: {errores.Count}.";
            FrmDialogoTematico.Mostrar(this, lblEstado.Text + (errores.Count == 0 ? "" : "\n\n" + string.Join("\n", errores.Take(10)) + (errores.Count > 10 ? "\n…" : "")), Text, MessageBoxButtons.OK, errores.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void Filtrar(object sender, EventArgs e) => Refrescar();
        private void Seleccionar(object sender, EventArgs e) => MostrarSeleccion();
        private void Previsualizar(object sender, EventArgs e) => VistaPrevia();

        private void Cambiar(object sender, EventArgs e)
        {
            if (Seleccion is not Destino destino || ClaveCatalogoSeleccionada is not string clave)
                return;

            opciones[destino.Id] = clave;
            Refrescar();
            lblEstado.Text = "Cambio pendiente de aplicar.";
        }

        private void Restaurar(object sender, EventArgs e)
        {
            if (Seleccion is not Destino destino)
                return;

            opciones.Remove(destino.Id);
            Refrescar();
            lblEstado.Text = "Restauración pendiente de aplicar.";
        }

        private void Restablecer(object sender, EventArgs e)
        {
            if (FrmDialogoTematico.Mostrar(this, "¿Restaurar todos los iconos de las ubicaciones disponibles?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            foreach (var destino in destinos)
                opciones.Remove(destino.Id);
            Refrescar();
            lblEstado.Text = "Restauración global pendiente de aplicar.";
        }

        private bool GuardarCambios()
        {
            try
            {
                PreferenciasIconos.Guardar(ruta, opciones);
                opcionesGuardadas.Clear();
                foreach (var par in opciones) opcionesGuardadas[par.Key] = par.Value;
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                FrmDialogoTematico.Mostrar(this, "No se pudo guardar la configuración: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void Aplicar(object sender, EventArgs e)
        {
            if (!GuardarCambios()) return;
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (ruta != null && PreferenciasIconos.HayCambios(opcionesGuardadas, opciones) &&
                e.CloseReason == CloseReason.UserClosing)
            {
                var respuesta = FrmDialogoTematico.Mostrar(this, "Hay cambios de iconos sin guardar. ¿Deseas guardarlos?", Text,
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (respuesta == DialogResult.Cancel || (respuesta == DialogResult.Yes && !GuardarCambios()))
                {
                    e.Cancel = true;
                    DialogResult = DialogResult.None;
                }
                else if (respuesta == DialogResult.Yes) DialogResult = DialogResult.OK;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            vista.Image = null;
            vistaVentana.Image = null;
            muestraMenu.Image = null;
            muestraBoton.Image = null;
            muestraReducida?.Dispose();
            foreach (var imagen in catalogo.Values)
                imagen.Dispose();
            base.OnFormClosed(e);
        }
    }
}
