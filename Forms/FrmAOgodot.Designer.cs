using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAOgodot
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAOgodot));
            btnActualizar = new Button();
            btnComprobar = new Button();
            lblEstado = new Label();
            btnDescartar = new Button();
            btnAbrirCarpeta = new Button();
            timerAbrir = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            tabsActividad = new TabControl();
            tabCambios = new TabPage();
            lvCambios = new ListView();
            columnHeader1 = new ColumnHeader();
            imageList1 = new ImageList(components);
            tabHistorial = new TabPage();
            lvHistorial = new ListView();
            colHistorialSha = new ColumnHeader();
            colHistorialFecha = new ColumnHeader();
            colHistorialMensaje = new ColumnHeader();
            tabConsola = new TabPage();
            tabGraficaCommits = new TabPage();
            txtConsola = new TextBox();
            menuActividad = new ContextMenuStrip(components);
            menuDesacoplarConsola = new ToolStripMenuItem();
            menuRepositorios = new ContextMenuStrip(components);
            menuAbrirCarpetaRepositorio = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            abrirCarpetaDelRepoToolStripMenuItem = new ToolStripMenuItem();
            elegirRutaDelRepoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            gitToolStripMenuItem = new ToolStripMenuItem();
            comprobarCambiosToolStripMenuItem = new ToolStripMenuItem();
            actualizarAOToolStripMenuItem = new ToolStripMenuItem();
            refrescarEstadoToolStripMenuItem = new ToolStripMenuItem();
            descartarCambiosLocalesToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cambiarRamaToolStripMenuItem = new ToolStripMenuItem();
            verCommitsNuevosToolStripMenuItem = new ToolStripMenuItem();
            verCommitsRecientesToolStripMenuItem = new ToolStripMenuItem();
            verDiffToolStripMenuItem = new ToolStripMenuItem();
            gestionarStashToolStripMenuItem = new ToolStripMenuItem();
            gestionarTagsToolStripMenuItem = new ToolStripMenuItem();
            estadisticasRepositorioToolStripMenuItem = new ToolStripMenuItem();
            resolverConflictosToolStripMenuItem = new ToolStripMenuItem();
            gestionarGitLabToolStripMenuItem = new ToolStripMenuItem();
            gestionarBitbucketToolStripMenuItem = new ToolStripMenuItem();
            gestionarActionsToolStripMenuItem = new ToolStripMenuItem();
            gestionarReleasesToolStripMenuItem = new ToolStripMenuItem();
            gestionarLabelsToolStripMenuItem = new ToolStripMenuItem();
            gestionarIssuesToolStripMenuItem = new ToolStripMenuItem();
            solicitudesRevisionToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparatorGitHub = new ToolStripSeparator();
            crearRepoEnGitHubToolStripMenuItem = new ToolStripMenuItem();
            publicarProyectoToolStripMenuItem = new ToolStripMenuItem();
            subirCambiosToolStripMenuItem = new ToolStripMenuItem();
            herramientasToolStripMenuItem = new ToolStripMenuItem();
            gestionarPluginsToolStripMenuItem = new ToolStripMenuItem();
            verLogsToolStripMenuItem = new ToolStripMenuItem();
            auditoriaGitToolStripMenuItem = new ToolStripMenuItem();
            analizarCodigoToolStripMenuItem = new ToolStripMenuItem();
            limpiarLogsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            comfiguraciònAvanzadaToolStripMenuItem = new ToolStripMenuItem();
            aparienciaToolStripMenuItem = new ToolStripMenuItem();


            iconosModernosToolStripMenuItem = new ToolStripMenuItem();
            editarColorAcentoToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            cambiarTemaRapidoToolStripMenuItem = new ToolStripMenuItem();
            manualToolStripMenuItem = new ToolStripMenuItem();
            buscarActualizacionesToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem = new ToolStripMenuItem();
            abrirGitHubDelProyectoToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabelVersion = new ToolStripStatusLabel();
            toolStripStatusLabelRepo = new ToolStripStatusLabel();
            toolStripStatusLabelRama = new ToolStripStatusLabel();
            toolStripStatusLabelCambios = new ToolStripStatusLabel();
            toolStripStatusLabelFecha = new ToolStripStatusLabel();
            toolStripStatusLabelOperacion = new ToolStripStatusLabel();
            timerFecha = new System.Windows.Forms.Timer(components);
            timerToast = new System.Windows.Forms.Timer(components);
            panelToast = new Panel();
            lblToast = new Label();
            btnCerrarToast = new Button();
            lblAppName = new Label();
            lblAppSubtitle = new Label();
            lblRepoCaption = new Label();
            lblRepoActual = new Label();
            lblActividad = new Label();
            lblActividadHelp = new Label();
            btnSubir = new Button();
            btnCambiarRama = new Button();
            btnCancelarOperacion = new Button();
            lineaCabecera = new Panel();
            lineaActividad = new Panel();
            barraAcciones = new TableLayoutPanel();
            panelRepositorios = new Panel();
            lblRepositorios = new Label();
            listaRepositorios = new ListBox();
            btnAgregarRepositorio = new Button();
            btnQuitarRepositorio = new Button();
            separadorRepositorios = new Panel();
            tabsRepositorios = new TabControl();
            tabRepositorio1 = new TabPage();
            tabRepositorio2 = new TabPage();
            tabRepositorio3 = new TabPage();
            tabRepositorio4 = new TabPage();
            tabRepositorio5 = new TabPage();
            tabRepositorio6 = new TabPage();
            tabsActividad.SuspendLayout();
            tabCambios.SuspendLayout();
            tabHistorial.SuspendLayout();
            tabConsola.SuspendLayout();
            menuActividad.SuspendLayout();
            menuRepositorios.SuspendLayout();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panelToast.SuspendLayout();
            barraAcciones.SuspendLayout();
            panelRepositorios.SuspendLayout();
            SuspendLayout();
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(225, 239, 255);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Dock = DockStyle.Fill;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Location = new Point(3, 3);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(161, 30);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "↻  Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnComprobar
            // 
            btnComprobar.Cursor = Cursors.Hand;
            btnComprobar.Dock = DockStyle.Fill;
            btnComprobar.FlatStyle = FlatStyle.Flat;
            btnComprobar.Location = new Point(170, 3);
            btnComprobar.Name = "btnComprobar";
            btnComprobar.Size = new Size(161, 30);
            btnComprobar.TabIndex = 2;
            btnComprobar.Text = "Comprobar";
            btnComprobar.UseVisualStyleBackColor = true;
            btnComprobar.Click += btnComprobar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.Black;
            lblEstado.Location = new Point(13, 302);
            lblEstado.Margin = new Padding(2, 0, 2, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 15);
            lblEstado.TabIndex = 3;
            lblEstado.Visible = false;
            // 
            // btnDescartar
            // 
            btnDescartar.Cursor = Cursors.Hand;
            btnDescartar.Dock = DockStyle.Fill;
            btnDescartar.FlatStyle = FlatStyle.Flat;
            btnDescartar.ForeColor = Color.FromArgb(150, 47, 47);
            btnDescartar.Location = new Point(838, 3);
            btnDescartar.Name = "btnDescartar";
            btnDescartar.Size = new Size(165, 30);
            btnDescartar.TabIndex = 4;
            btnDescartar.Text = "Descartar cambios";
            btnDescartar.UseVisualStyleBackColor = false;
            btnDescartar.Click += btnDescartar_Click;
            // 
            // btnAbrirCarpeta
            // 
            btnAbrirCarpeta.Cursor = Cursors.Hand;
            btnAbrirCarpeta.Dock = DockStyle.Fill;
            btnAbrirCarpeta.FlatStyle = FlatStyle.Flat;
            btnAbrirCarpeta.Location = new Point(504, 3);
            btnAbrirCarpeta.Name = "btnAbrirCarpeta";
            btnAbrirCarpeta.Size = new Size(161, 30);
            btnAbrirCarpeta.TabIndex = 5;
            btnAbrirCarpeta.Text = "Abrir carpeta";
            btnAbrirCarpeta.UseVisualStyleBackColor = true;
            btnAbrirCarpeta.Click += btnAbrirCarpeta_Click;
            // 
            // timerAbrir
            // 
            timerAbrir.Interval = 300;
            timerAbrir.Tick += timerAbrir_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(17, 610);
            progressBar1.Margin = new Padding(2);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(1006, 5);
            progressBar1.TabIndex = 8;
            progressBar1.Visible = false;
            // 
            // tabsActividad
            // 
            tabsActividad.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabsActividad.ContextMenuStrip = menuActividad;
            tabsActividad.Controls.Add(tabCambios);
            tabsActividad.Controls.Add(tabHistorial);
            tabsActividad.Controls.Add(tabConsola);
            tabsActividad.Controls.Add(tabGraficaCommits);
            tabsActividad.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabsActividad.ItemSize = new Size(150, 28);
            tabsActividad.Location = new Point(212, 205);
            tabsActividad.Name = "tabsActividad";
            tabsActividad.SelectedIndex = 0;
            tabsActividad.Size = new Size(805, 402);
            tabsActividad.SizeMode = TabSizeMode.Fixed;
            tabsActividad.TabIndex = 46;
            tabsActividad.DrawItem += tabsActividad_DrawItem;
            tabsActividad.SelectedIndexChanged += tabsActividad_SelectedIndexChanged;
            // 
            // tabCambios
            // 
            tabCambios.Controls.Add(lvCambios);
            tabCambios.Location = new Point(4, 32);
            tabCambios.Name = "tabCambios";
            tabCambios.Padding = new Padding(3);
            tabCambios.Size = new Size(797, 366);
            tabCambios.TabIndex = 0;
            tabCambios.Text = "Cambios";
            tabCambios.UseVisualStyleBackColor = true;
            // 
            // lvCambios
            // 
            lvCambios.BackColor = Color.White;
            lvCambios.BorderStyle = BorderStyle.FixedSingle;
            lvCambios.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            lvCambios.Dock = DockStyle.Fill;
            lvCambios.Font = new Font("Segoe UI", 10F);
            lvCambios.FullRowSelect = true;
            lvCambios.HeaderStyle = ColumnHeaderStyle.None;
            lvCambios.Location = new Point(3, 3);
            lvCambios.Margin = new Padding(2);
            lvCambios.Name = "lvCambios";
            lvCambios.Size = new Size(791, 360);
            lvCambios.SmallImageList = imageList1;
            lvCambios.TabIndex = 6;
            lvCambios.UseCompatibleStateImageBehavior = false;
            lvCambios.View = View.Details;
            lvCambios.Resize += lvCambios_Resize;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "";
            columnHeader1.Width = 670;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "success");
            imageList1.Images.SetKeyName(1, "error");
            imageList1.Images.SetKeyName(2, "warning");
            imageList1.Images.SetKeyName(3, "folder");
            imageList1.Images.SetKeyName(4, "file");
            imageList1.Images.SetKeyName(5, "info");
            imageList1.Images.SetKeyName(6, "line");
            imageList1.Images.SetKeyName(7, "size");
            imageList1.Images.SetKeyName(8, "time");
            imageList1.Images.SetKeyName(9, "salir");
            // 
            // tabHistorial
            // 
            tabHistorial.Controls.Add(lvHistorial);
            tabHistorial.Location = new Point(4, 32);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Padding = new Padding(3);
            tabHistorial.Size = new Size(797, 366);
            tabHistorial.TabIndex = 1;
            tabHistorial.Text = "Historial";
            tabHistorial.UseVisualStyleBackColor = true;
            // 
            // lvHistorial
            // 
            lvHistorial.Columns.AddRange(new ColumnHeader[] { colHistorialSha, colHistorialFecha, colHistorialMensaje });
            lvHistorial.Dock = DockStyle.Fill;
            lvHistorial.FullRowSelect = true;
            lvHistorial.Location = new Point(3, 3);
            lvHistorial.Name = "lvHistorial";
            lvHistorial.Size = new Size(791, 360);
            lvHistorial.TabIndex = 0;
            lvHistorial.UseCompatibleStateImageBehavior = false;
            lvHistorial.View = View.Details;
            lvHistorial.DoubleClick += lvHistorial_DoubleClick;
            lvHistorial.Resize += lvHistorial_Resize;
            // 
            // colHistorialSha
            // 
            colHistorialSha.Text = "SHA";
            colHistorialSha.Width = 85;
            // 
            // colHistorialFecha
            // 
            colHistorialFecha.Text = "Fecha";
            colHistorialFecha.Width = 95;
            // 
            // colHistorialMensaje
            // 
            colHistorialMensaje.Text = "Mensaje";
            colHistorialMensaje.Width = 285;
            // 
            // tabConsola
            // 
            tabConsola.Controls.Add(txtConsola);
            tabConsola.Location = new Point(4, 32);
            tabConsola.Name = "tabConsola";
            tabConsola.Padding = new Padding(3);
            tabConsola.Size = new Size(797, 366);
            tabConsola.TabIndex = 2;
            tabConsola.Text = "Consola Git";
            tabConsola.UseVisualStyleBackColor = true;
            // tabGraficaCommits
            tabGraficaCommits.Name = "tabGraficaCommits";
            tabGraficaCommits.Text = "Gráfica de commits";
            tabGraficaCommits.Padding = new Padding(3);
            tabGraficaCommits.TabIndex = 3;
            tabGraficaCommits.UseVisualStyleBackColor = false;
            // 
            // txtConsola
            // 
            txtConsola.Dock = DockStyle.Fill;
            txtConsola.Font = new Font("Consolas", 9F);
            txtConsola.Location = new Point(3, 3);
            txtConsola.Multiline = true;
            txtConsola.Name = "txtConsola";
            txtConsola.ReadOnly = true;
            txtConsola.ScrollBars = ScrollBars.Both;
            txtConsola.Size = new Size(791, 360);
            txtConsola.TabIndex = 0;
            txtConsola.WordWrap = false;
            // 
            // menuActividad
            // 
            menuActividad.Items.AddRange(new ToolStripItem[] { menuDesacoplarConsola });
            menuActividad.Name = "menuActividad";
            menuActividad.Size = new Size(197, 26);
            menuActividad.Opening += menuActividad_Opening;
            // 
            // menuDesacoplarConsola
            // 
            menuDesacoplarConsola.Name = "menuDesacoplarConsola";
            menuDesacoplarConsola.Size = new Size(196, 22);
            menuDesacoplarConsola.Text = "Desacoplar Consola Git";
            menuDesacoplarConsola.Click += menuDesacoplarConsola_Click;
            //
            // menuRepositorios
            //
            menuRepositorios.Items.AddRange(new ToolStripItem[] { menuAbrirCarpetaRepositorio });
            menuRepositorios.Name = "menuRepositorios";
            menuRepositorios.Size = new Size(181, 26);
            menuRepositorios.Opening += menuRepositorios_Opening;
            //
            // menuAbrirCarpetaRepositorio
            //
            menuAbrirCarpetaRepositorio.Name = "menuAbrirCarpetaRepositorio";
            menuAbrirCarpetaRepositorio.Size = new Size(180, 22);
            menuAbrirCarpetaRepositorio.Text = "Ir a la carpeta";
            menuAbrirCarpetaRepositorio.ToolTipText = "Abre la carpeta de este repositorio en el Explorador de Windows sin cambiar el repositorio activo.";
            menuAbrirCarpetaRepositorio.Click += menuAbrirCarpetaRepositorio_Click;
            //
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, gitToolStripMenuItem, herramientasToolStripMenuItem, aparienciaToolStripMenuItem, ayudaToolStripMenuItem, toolStripSeparator2, cambiarTemaRapidoToolStripMenuItem, comfiguraciònAvanzadaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 1, 0, 1);
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Size = new Size(1040, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirCarpetaDelRepoToolStripMenuItem, elegirRutaDelRepoToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 22);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // abrirCarpetaDelRepoToolStripMenuItem
            // 
            abrirCarpetaDelRepoToolStripMenuItem.Name = "abrirCarpetaDelRepoToolStripMenuItem";
            abrirCarpetaDelRepoToolStripMenuItem.Size = new Size(188, 22);
            abrirCarpetaDelRepoToolStripMenuItem.Text = "Abrir carpeta del repo";
            abrirCarpetaDelRepoToolStripMenuItem.Click += abrirCarpetaToolStripMenuItem_Click;
            // 
            // elegirRutaDelRepoToolStripMenuItem
            // 
            elegirRutaDelRepoToolStripMenuItem.Name = "elegirRutaDelRepoToolStripMenuItem";
            elegirRutaDelRepoToolStripMenuItem.Size = new Size(188, 22);
            elegirRutaDelRepoToolStripMenuItem.Text = "Elegir ruta del repo";
            elegirRutaDelRepoToolStripMenuItem.Click += abrirCarpetaDelRepoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(188, 22);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // gitToolStripMenuItem
            // 
            gitToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { comprobarCambiosToolStripMenuItem, actualizarAOToolStripMenuItem, refrescarEstadoToolStripMenuItem, descartarCambiosLocalesToolStripMenuItem, toolStripSeparator1, cambiarRamaToolStripMenuItem, verCommitsNuevosToolStripMenuItem, verCommitsRecientesToolStripMenuItem, verDiffToolStripMenuItem, gestionarStashToolStripMenuItem, gestionarTagsToolStripMenuItem, estadisticasRepositorioToolStripMenuItem, resolverConflictosToolStripMenuItem, gestionarGitLabToolStripMenuItem, gestionarBitbucketToolStripMenuItem, solicitudesRevisionToolStripMenuItem, toolStripSeparatorGitHub, crearRepoEnGitHubToolStripMenuItem, publicarProyectoToolStripMenuItem, subirCambiosToolStripMenuItem });
            gitToolStripMenuItem.Name = "gitToolStripMenuItem";
            gitToolStripMenuItem.Size = new Size(34, 22);
            gitToolStripMenuItem.Text = "Git";
            // 
            // comprobarCambiosToolStripMenuItem
            // 
            comprobarCambiosToolStripMenuItem.Name = "comprobarCambiosToolStripMenuItem";
            comprobarCambiosToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.C;
            comprobarCambiosToolStripMenuItem.Size = new Size(297, 22);
            comprobarCambiosToolStripMenuItem.Text = "Comprobar Cambios";
            comprobarCambiosToolStripMenuItem.Click += comprobarCambiosToolStripMenuItem_Click;
            // 
            // actualizarAOToolStripMenuItem
            // 
            actualizarAOToolStripMenuItem.Name = "actualizarAOToolStripMenuItem";
            actualizarAOToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            actualizarAOToolStripMenuItem.Size = new Size(297, 22);
            actualizarAOToolStripMenuItem.Text = "Actualizar Cambios";
            actualizarAOToolStripMenuItem.Click += btnActualizar_Click;
            // 
            // refrescarEstadoToolStripMenuItem
            // 
            refrescarEstadoToolStripMenuItem.Name = "refrescarEstadoToolStripMenuItem";
            refrescarEstadoToolStripMenuItem.ShortcutKeys = Keys.F5;
            refrescarEstadoToolStripMenuItem.Size = new Size(297, 22);
            refrescarEstadoToolStripMenuItem.Text = "Refrescar estado local";
            refrescarEstadoToolStripMenuItem.Click += refrescarEstadoToolStripMenuItem_Click;
            // 
            // descartarCambiosLocalesToolStripMenuItem
            // 
            descartarCambiosLocalesToolStripMenuItem.Name = "descartarCambiosLocalesToolStripMenuItem";
            descartarCambiosLocalesToolStripMenuItem.Size = new Size(297, 22);
            descartarCambiosLocalesToolStripMenuItem.Text = "Descartar Cambios Locales";
            descartarCambiosLocalesToolStripMenuItem.Click += descartarCambiosLocalesToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(294, 6);
            // 
            // cambiarRamaToolStripMenuItem
            // 
            cambiarRamaToolStripMenuItem.Name = "cambiarRamaToolStripMenuItem";
            cambiarRamaToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.B;
            cambiarRamaToolStripMenuItem.Size = new Size(297, 22);
            cambiarRamaToolStripMenuItem.Text = "Cambiar Rama";
            cambiarRamaToolStripMenuItem.Click += cambiarDeRamaToolStripMenuItem_Click;
            // 
            // verCommitsNuevosToolStripMenuItem
            // 
            verCommitsNuevosToolStripMenuItem.Name = "verCommitsNuevosToolStripMenuItem";
            verCommitsNuevosToolStripMenuItem.Size = new Size(297, 22);
            verCommitsNuevosToolStripMenuItem.Text = "Ver Commits nuevos";
            verCommitsNuevosToolStripMenuItem.Click += verCommitsNuevosToolStripMenuItem_Click;
            // 
            // verCommitsRecientesToolStripMenuItem
            // 
            verCommitsRecientesToolStripMenuItem.Name = "verCommitsRecientesToolStripMenuItem";
            verCommitsRecientesToolStripMenuItem.Size = new Size(297, 22);
            verCommitsRecientesToolStripMenuItem.Text = "Ver Commits Recientes";
            verCommitsRecientesToolStripMenuItem.Click += verCommitsRecientesToolStripMenuItem_Click;
            // 
            // verDiffToolStripMenuItem
            // 
            verDiffToolStripMenuItem.Name = "verDiffToolStripMenuItem";
            verDiffToolStripMenuItem.Size = new Size(297, 22);
            verDiffToolStripMenuItem.Text = "Ver diferencias (diff)...";
            verDiffToolStripMenuItem.Click += verDiffToolStripMenuItem_Click;
            // 
            // gestionarStashToolStripMenuItem
            // 
            gestionarStashToolStripMenuItem.Name = "gestionarStashToolStripMenuItem";
            gestionarStashToolStripMenuItem.Size = new Size(297, 22);
            gestionarStashToolStripMenuItem.Text = "Gestionar Stash...";
            gestionarStashToolStripMenuItem.Click += gestionarStashToolStripMenuItem_Click;
            // 
            // gestionarTagsToolStripMenuItem
            // 
            gestionarTagsToolStripMenuItem.Name = "gestionarTagsToolStripMenuItem";
            gestionarTagsToolStripMenuItem.Size = new Size(297, 22);
            gestionarTagsToolStripMenuItem.Text = "Gestionar Tags...";
            gestionarTagsToolStripMenuItem.Click += gestionarTagsToolStripMenuItem_Click;
            // 
            // estadisticasRepositorioToolStripMenuItem
            // 
            estadisticasRepositorioToolStripMenuItem.Name = "estadisticasRepositorioToolStripMenuItem";
            estadisticasRepositorioToolStripMenuItem.Size = new Size(297, 22);
            estadisticasRepositorioToolStripMenuItem.Text = "Estadísticas del repositorio...";
            estadisticasRepositorioToolStripMenuItem.Click += estadisticasRepositorioToolStripMenuItem_Click;
            // 
            // resolverConflictosToolStripMenuItem
            // 
            resolverConflictosToolStripMenuItem.Name = "resolverConflictosToolStripMenuItem";
            resolverConflictosToolStripMenuItem.Size = new Size(297, 22);
            resolverConflictosToolStripMenuItem.Text = "Resolver conflictos...";
            resolverConflictosToolStripMenuItem.Click += resolverConflictosToolStripMenuItem_Click;
            // 
            // gestionarGitLabToolStripMenuItem
            // 
            gestionarGitLabToolStripMenuItem.Name = "gestionarGitLabToolStripMenuItem";
            gestionarGitLabToolStripMenuItem.Size = new Size(297, 22);
            gestionarGitLabToolStripMenuItem.Text = "GitLab — Proyectos...";
            gestionarGitLabToolStripMenuItem.Click += gestionarGitLabToolStripMenuItem_Click;
            gestionarBitbucketToolStripMenuItem.Name = "gestionarBitbucketToolStripMenuItem";
            gestionarBitbucketToolStripMenuItem.Text = "Bitbucket — Repositorios...";
            gestionarBitbucketToolStripMenuItem.Click += gestionarBitbucketToolStripMenuItem_Click;
            // 
            // solicitudesRevisionToolStripMenuItem
            // 
            solicitudesRevisionToolStripMenuItem.Name = "solicitudesRevisionToolStripMenuItem";
            solicitudesRevisionToolStripMenuItem.Size = new Size(297, 22);
            solicitudesRevisionToolStripMenuItem.Text = "Pull Requests / Merge Requests...";
            solicitudesRevisionToolStripMenuItem.Click += solicitudesRevisionToolStripMenuItem_Click;
            // 
            // toolStripSeparatorGitHub
            // 
            toolStripSeparatorGitHub.Name = "toolStripSeparatorGitHub";
            toolStripSeparatorGitHub.Size = new Size(294, 6);
            // 
            gestionarActionsToolStripMenuItem.Name = "gestionarActionsToolStripMenuItem";
            gestionarActionsToolStripMenuItem.Text = "GitHub — Actions...";
            gestionarActionsToolStripMenuItem.Click += gestionarActionsToolStripMenuItem_Click;
            gestionarReleasesToolStripMenuItem.Name = "gestionarReleasesToolStripMenuItem";
            gestionarReleasesToolStripMenuItem.Text = "GitHub — Releases y tags...";
            gestionarReleasesToolStripMenuItem.Click += gestionarReleasesToolStripMenuItem_Click;
            gestionarLabelsToolStripMenuItem.Name = "gestionarLabelsToolStripMenuItem";
            gestionarLabelsToolStripMenuItem.Text = "GitHub — Etiquetas...";
            gestionarLabelsToolStripMenuItem.ToolTipText = "Consultar y crear etiquetas de incidencias GitHub.";
            gestionarLabelsToolStripMenuItem.Click += gestionarLabelsToolStripMenuItem_Click;
            gestionarIssuesToolStripMenuItem.Name = "gestionarIssuesToolStripMenuItem";
            gestionarIssuesToolStripMenuItem.Text = "GitHub — Gestión de Issues...";
            gestionarIssuesToolStripMenuItem.ToolTipText = "Consulta, crea y edita incidencias sin iniciar un commit.";
            gestionarIssuesToolStripMenuItem.Click += gestionarIssuesToolStripMenuItem_Click;
            // crearRepoEnGitHubToolStripMenuItem
            // 
            crearRepoEnGitHubToolStripMenuItem.Name = "crearRepoEnGitHubToolStripMenuItem";
            crearRepoEnGitHubToolStripMenuItem.Size = new Size(297, 22);
            crearRepoEnGitHubToolStripMenuItem.Text = "Crear repo en GitHub...";
            crearRepoEnGitHubToolStripMenuItem.Click += crearRepoEnGitHubToolStripMenuItem_Click;
            publicarProyectoToolStripMenuItem.Name = "publicarProyectoToolStripMenuItem";
            publicarProyectoToolStripMenuItem.Text = "Publicar proyecto existente en GitHub...";
            publicarProyectoToolStripMenuItem.Click += publicarProyectoToolStripMenuItem_Click;
            // 
            // subirCambiosToolStripMenuItem
            // 
            subirCambiosToolStripMenuItem.Name = "subirCambiosToolStripMenuItem";
            subirCambiosToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            subirCambiosToolStripMenuItem.Size = new Size(297, 22);
            subirCambiosToolStripMenuItem.Text = "Subir Cambios";
            subirCambiosToolStripMenuItem.Click += subirCambiosToolStripMenuItem_Click;
            // 
            // herramientasToolStripMenuItem
            // 
            herramientasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarPluginsToolStripMenuItem, verLogsToolStripMenuItem, auditoriaGitToolStripMenuItem, analizarCodigoToolStripMenuItem, limpiarLogsToolStripMenuItem, gestionarActionsToolStripMenuItem, gestionarReleasesToolStripMenuItem, gestionarLabelsToolStripMenuItem, gestionarIssuesToolStripMenuItem });
            herramientasToolStripMenuItem.Name = "herramientasToolStripMenuItem";
            herramientasToolStripMenuItem.Size = new Size(90, 22);
            herramientasToolStripMenuItem.Text = "Herramientas";
            // 
            // gestionarPluginsToolStripMenuItem
            // 
            gestionarPluginsToolStripMenuItem.Name = "gestionarPluginsToolStripMenuItem";
            gestionarPluginsToolStripMenuItem.Size = new Size(312, 22);
            gestionarPluginsToolStripMenuItem.Text = "Gestionar complementos...";
            gestionarPluginsToolStripMenuItem.Click += gestionarPluginsToolStripMenuItem_Click;
            // 
            // verLogsToolStripMenuItem
            // 
            verLogsToolStripMenuItem.Name = "verLogsToolStripMenuItem";
            verLogsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            verLogsToolStripMenuItem.Size = new Size(312, 22);
            verLogsToolStripMenuItem.Text = "Ver Logs";
            verLogsToolStripMenuItem.Click += verLogsToolStripMenuItem_Click;
            // 
            // auditoriaGitToolStripMenuItem
            // 
            auditoriaGitToolStripMenuItem.Name = "auditoriaGitToolStripMenuItem";
            auditoriaGitToolStripMenuItem.Size = new Size(312, 22);
            auditoriaGitToolStripMenuItem.Text = "Auditoría Git...";
            auditoriaGitToolStripMenuItem.Click += auditoriaGitToolStripMenuItem_Click;
            // 
            // analizarCodigoToolStripMenuItem
            //
            analizarCodigoToolStripMenuItem.Name = "analizarCodigoToolStripMenuItem";
            analizarCodigoToolStripMenuItem.Size = new Size(312, 22);
            analizarCodigoToolStripMenuItem.Text = "Analizar código...";
            analizarCodigoToolStripMenuItem.Click += analizarCodigoToolStripMenuItem_Click;
            //
            // limpiarLogsToolStripMenuItem
            // 
            limpiarLogsToolStripMenuItem.Name = "limpiarLogsToolStripMenuItem";
            limpiarLogsToolStripMenuItem.Size = new Size(312, 22);
            limpiarLogsToolStripMenuItem.Text = "Limpiar Logs";
            limpiarLogsToolStripMenuItem.Click += limpiarLogsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Alignment = ToolStripItemAlignment.Right;
            toolStripSeparator2.Size = new Size(6, 22);
            // 
            // comfiguraciònAvanzadaToolStripMenuItem
            // 
            comfiguraciònAvanzadaToolStripMenuItem.Name = "comfiguraciònAvanzadaToolStripMenuItem";
            comfiguraciònAvanzadaToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Oemcomma;
            comfiguraciònAvanzadaToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            comfiguraciònAvanzadaToolStripMenuItem.Size = new Size(140, 22);
            comfiguraciònAvanzadaToolStripMenuItem.Text = "⚙ Configurar AOUpdate";
            comfiguraciònAvanzadaToolStripMenuItem.AccessibleName = "Configurar AOUpdate";
            comfiguraciònAvanzadaToolStripMenuItem.AutoToolTip = false;
            comfiguraciònAvanzadaToolStripMenuItem.ToolTipText = "Configurar AOUpdate";
            comfiguraciònAvanzadaToolStripMenuItem.Click += configuracionAvanzadaToolStripMenuItem_Click;
            // 
            // aparienciaToolStripMenuItem
            // 
            aparienciaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { iconosModernosToolStripMenuItem, editarColorAcentoToolStripMenuItem });
            aparienciaToolStripMenuItem.Name = "aparienciaToolStripMenuItem";
            aparienciaToolStripMenuItem.Size = new Size(75, 22);
            aparienciaToolStripMenuItem.Text = "Apariencia";
            // 
            // cambiarTemaRapidoToolStripMenuItem
            // 
            cambiarTemaRapidoToolStripMenuItem.Name = "cambiarTemaRapidoToolStripMenuItem";
            cambiarTemaRapidoToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            cambiarTemaRapidoToolStripMenuItem.Text = "Cambiar tema";
            cambiarTemaRapidoToolStripMenuItem.Click += cambiarTemaRapidoToolStripMenuItem_Click;
            // 
            // iconosModernosToolStripMenuItem
            // 
            iconosModernosToolStripMenuItem.Name = "iconosModernosToolStripMenuItem";
            iconosModernosToolStripMenuItem.Size = new Size(231, 22);
            iconosModernosToolStripMenuItem.Text = "Gestor de iconos...";
            iconosModernosToolStripMenuItem.Click += iconosModernosToolStripMenuItem_Click;
            // 
            // editarColorAcentoToolStripMenuItem
            // 
            editarColorAcentoToolStripMenuItem.Name = "editarColorAcentoToolStripMenuItem";
            editarColorAcentoToolStripMenuItem.Size = new Size(231, 22);
            editarColorAcentoToolStripMenuItem.Text = "Personalizar color de acento...";
            editarColorAcentoToolStripMenuItem.Click += editarColorAcentoToolStripMenuItem_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manualToolStripMenuItem, buscarActualizacionesToolStripMenuItem, acercaDeToolStripMenuItem, abrirGitHubDelProyectoToolStripMenuItem });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            ayudaToolStripMenuItem.Size = new Size(53, 22);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // manualToolStripMenuItem
            //
            manualToolStripMenuItem.Name = "manualToolStripMenuItem";
            manualToolStripMenuItem.Size = new Size(210, 22);
            manualToolStripMenuItem.Text = "Manual";
            manualToolStripMenuItem.Click += manualToolStripMenuItem_Click;
            //
            // buscarActualizacionesToolStripMenuItem
            // 
            buscarActualizacionesToolStripMenuItem.Name = "buscarActualizacionesToolStripMenuItem";
            buscarActualizacionesToolStripMenuItem.Size = new Size(210, 22);
            buscarActualizacionesToolStripMenuItem.Text = "Buscar actualizaciones...";
            buscarActualizacionesToolStripMenuItem.Click += buscarActualizacionesToolStripMenuItem_Click;
            // 
            // acercaDeToolStripMenuItem
            // 
            acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            acercaDeToolStripMenuItem.Size = new Size(210, 22);
            acercaDeToolStripMenuItem.Text = "Acerca de...";
            acercaDeToolStripMenuItem.Click += acercaDeToolStripMenuItem_Click;
            // 
            // abrirGitHubDelProyectoToolStripMenuItem
            // 
            abrirGitHubDelProyectoToolStripMenuItem.Name = "abrirGitHubDelProyectoToolStripMenuItem";
            abrirGitHubDelProyectoToolStripMenuItem.Size = new Size(210, 22);
            abrirGitHubDelProyectoToolStripMenuItem.Text = "Abrir GitHub del proyecto";
            abrirGitHubDelProyectoToolStripMenuItem.Click += abrirGitHubToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = SystemColors.Control;
            statusStrip1.ImageScalingSize = new Size(0, 0);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelVersion, toolStripStatusLabelRepo, toolStripStatusLabelRama, toolStripStatusLabelCambios, toolStripStatusLabelFecha, toolStripStatusLabelOperacion });
            statusStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            statusStrip1.Location = new Point(0, 628);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 10, 0);
            statusStrip1.Size = new Size(1040, 22);
            statusStrip1.Stretch = false;
            statusStrip1.TabIndex = 9;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabelVersion
            // 
            toolStripStatusLabelVersion.Alignment = ToolStripItemAlignment.Right;
            toolStripStatusLabelVersion.ForeColor = SystemColors.ControlText;
            toolStripStatusLabelVersion.Name = "toolStripStatusLabelVersion";
            toolStripStatusLabelVersion.Size = new Size(37, 17);
            toolStripStatusLabelVersion.Text = "v1.0.3";
            toolStripStatusLabelVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // toolStripStatusLabelRepo
            // 
            toolStripStatusLabelRepo.Name = "toolStripStatusLabelRepo";
            toolStripStatusLabelRepo.Size = new Size(124, 17);
            toolStripStatusLabelRepo.Text = "Repo: No configurado";
            // 
            // toolStripStatusLabelRama
            // 
            toolStripStatusLabelRama.Name = "toolStripStatusLabelRama";
            toolStripStatusLabelRama.Size = new Size(55, 17);
            toolStripStatusLabelRama.Text = "Rama: —";
            toolStripStatusLabelRama.ToolTipText = "Rama local actual";
            // 
            // toolStripStatusLabelCambios
            // 
            toolStripStatusLabelCambios.Name = "toolStripStatusLabelCambios";
            toolStripStatusLabelCambios.Size = new Size(72, 17);
            toolStripStatusLabelCambios.Text = "Cambios: —";
            toolStripStatusLabelCambios.ToolTipText = "Archivos con cambios locales";
            // 
            // toolStripStatusLabelFecha
            // 
            toolStripStatusLabelFecha.Name = "toolStripStatusLabelFecha";
            toolStripStatusLabelFecha.Size = new Size(132, 17);
            toolStripStatusLabelFecha.Spring = true;
            toolStripStatusLabelFecha.Text = "Remoto: sin comprobar";
            toolStripStatusLabelFecha.TextAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabelFecha.ToolTipText = "El estado de conexión solo se verifica al realizar fetch, push o pull";
            // 
            // toolStripStatusLabelOperacion
            // 
            toolStripStatusLabelOperacion.Alignment = ToolStripItemAlignment.Right;
            toolStripStatusLabelOperacion.Name = "toolStripStatusLabelOperacion";
            toolStripStatusLabelOperacion.Size = new Size(80, 17);
            toolStripStatusLabelOperacion.Text = "● Git en curso";
            toolStripStatusLabelOperacion.Visible = false;
            // 
            // timerFecha
            // 
            timerFecha.Enabled = true;
            timerFecha.Interval = 30000;
            timerFecha.Tick += timerFecha_Tick;
            // 
            // timerToast
            // 
            timerToast.Interval = 4500;
            timerToast.Tick += timerToast_Tick;
            // 
            // panelToast
            // 
            panelToast.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panelToast.BackColor = Color.FromArgb(228, 244, 234);
            panelToast.BorderStyle = BorderStyle.FixedSingle;
            panelToast.Controls.Add(lblToast);
            panelToast.Controls.Add(btnCerrarToast);
            panelToast.Location = new Point(655, 551);
            panelToast.Name = "panelToast";
            panelToast.Size = new Size(365, 56);
            panelToast.TabIndex = 40;
            panelToast.Visible = false;
            // 
            // lblToast
            // 
            lblToast.Dock = DockStyle.Fill;
            lblToast.ForeColor = Color.FromArgb(30, 75, 51);
            lblToast.Location = new Point(0, 0);
            lblToast.Name = "lblToast";
            lblToast.Padding = new Padding(10, 4, 4, 4);
            lblToast.Size = new Size(333, 54);
            lblToast.TabIndex = 0;
            lblToast.Text = "Operación terminada";
            lblToast.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCerrarToast
            // 
            btnCerrarToast.Dock = DockStyle.Right;
            btnCerrarToast.FlatStyle = FlatStyle.Flat;
            btnCerrarToast.Location = new Point(333, 0);
            btnCerrarToast.Name = "btnCerrarToast";
            btnCerrarToast.Size = new Size(30, 54);
            btnCerrarToast.TabIndex = 1;
            btnCerrarToast.Text = "×";
            btnCerrarToast.UseVisualStyleBackColor = false;
            btnCerrarToast.Click += btnCerrarToast_Click;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblAppName.ForeColor = Color.FromArgb(29, 55, 86);
            lblAppName.Location = new Point(17, 26);
            lblAppName.Margin = new Padding(2, 0, 2, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(144, 37);
            lblAppName.TabIndex = 20;
            lblAppName.Text = "AOUpdate";
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.ForeColor = Color.FromArgb(97, 111, 128);
            lblAppSubtitle.Location = new Point(18, 64);
            lblAppSubtitle.Margin = new Padding(2, 0, 2, 0);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(224, 15);
            lblAppSubtitle.TabIndex = 21;
            lblAppSubtitle.Text = "Gestión de repositorios Git para Windows";
            // 
            // lblRepoCaption
            // 
            lblRepoCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRepoCaption.AutoSize = true;
            lblRepoCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblRepoCaption.ForeColor = Color.FromArgb(97, 111, 128);
            lblRepoCaption.Location = new Point(824, 35);
            lblRepoCaption.Margin = new Padding(2, 0, 2, 0);
            lblRepoCaption.Name = "lblRepoCaption";
            lblRepoCaption.Size = new Size(122, 13);
            lblRepoCaption.TabIndex = 22;
            lblRepoCaption.Text = "REPOSITORIO ACTUAL";
            // 
            // lblRepoActual
            // 
            lblRepoActual.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRepoActual.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblRepoActual.ForeColor = Color.FromArgb(29, 55, 86);
            lblRepoActual.Location = new Point(771, 50);
            lblRepoActual.Margin = new Padding(2, 0, 2, 0);
            lblRepoActual.Name = "lblRepoActual";
            lblRepoActual.Size = new Size(227, 20);
            lblRepoActual.TabIndex = 23;
            lblRepoActual.Text = "Sin repositorio configurado";
            lblRepoActual.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblActividad
            // 
            lblActividad.AutoSize = true;
            lblActividad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblActividad.ForeColor = Color.FromArgb(29, 55, 86);
            lblActividad.Location = new Point(17, 137);
            lblActividad.Margin = new Padding(2, 0, 2, 0);
            lblActividad.Name = "lblActividad";
            lblActividad.Size = new Size(104, 21);
            lblActividad.TabIndex = 28;
            lblActividad.Text = "Actividad Git";
            // 
            // lblActividadHelp
            // 
            lblActividadHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActividadHelp.ForeColor = Color.FromArgb(97, 111, 128);
            lblActividadHelp.Location = new Point(720, 140);
            lblActividadHelp.Margin = new Padding(2, 0, 2, 0);
            lblActividadHelp.Name = "lblActividadHelp";
            lblActividadHelp.Size = new Size(148, 13);
            lblActividadHelp.TabIndex = 29;
            lblActividadHelp.Text = "Cambios, historial y mensajes Git";
            lblActividadHelp.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSubir
            // 
            btnSubir.Cursor = Cursors.Hand;
            btnSubir.Dock = DockStyle.Fill;
            btnSubir.FlatStyle = FlatStyle.Flat;
            btnSubir.Location = new Point(337, 3);
            btnSubir.Name = "btnSubir";
            btnSubir.Size = new Size(161, 30);
            btnSubir.TabIndex = 25;
            btnSubir.Text = "Commit + Push";
            btnSubir.UseVisualStyleBackColor = true;
            btnSubir.Click += subirCambiosToolStripMenuItem_Click;
            // 
            // btnCambiarRama
            // 
            btnCambiarRama.Cursor = Cursors.Hand;
            btnCambiarRama.Dock = DockStyle.Fill;
            btnCambiarRama.FlatStyle = FlatStyle.Flat;
            btnCambiarRama.Location = new Point(671, 3);
            btnCambiarRama.Name = "btnCambiarRama";
            btnCambiarRama.Size = new Size(161, 30);
            btnCambiarRama.TabIndex = 26;
            btnCambiarRama.Text = "Cambiar rama";
            btnCambiarRama.UseVisualStyleBackColor = true;
            btnCambiarRama.Click += cambiarDeRamaToolStripMenuItem_Click;
            // 
            // btnCancelarOperacion
            // 
            btnCancelarOperacion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelarOperacion.BackColor = Color.FromArgb(255, 238, 238);
            btnCancelarOperacion.FlatStyle = FlatStyle.Flat;
            btnCancelarOperacion.ForeColor = Color.FromArgb(155, 43, 43);
            btnCancelarOperacion.Location = new Point(882, 135);
            btnCancelarOperacion.Name = "btnCancelarOperacion";
            btnCancelarOperacion.Size = new Size(116, 23);
            btnCancelarOperacion.TabIndex = 31;
            btnCancelarOperacion.Text = "■ Cancelar";
            btnCancelarOperacion.UseVisualStyleBackColor = false;
            btnCancelarOperacion.Visible = false;
            btnCancelarOperacion.Click += btnCancelarOperacion_Click;
            // 
            // lineaCabecera
            // 
            lineaCabecera.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lineaCabecera.BackColor = Color.FromArgb(223, 229, 236);
            lineaCabecera.Location = new Point(17, 85);
            lineaCabecera.Margin = new Padding(2);
            lineaCabecera.Name = "lineaCabecera";
            lineaCabecera.Size = new Size(1006, 1);
            lineaCabecera.TabIndex = 24;
            // 
            // lineaActividad
            // 
            lineaActividad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lineaActividad.BackColor = Color.FromArgb(223, 229, 236);
            lineaActividad.Location = new Point(17, 619);
            lineaActividad.Margin = new Padding(2);
            lineaActividad.Name = "lineaActividad";
            lineaActividad.Size = new Size(1006, 1);
            lineaActividad.TabIndex = 30;
            // 
            // barraAcciones
            // 
            barraAcciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barraAcciones.ColumnCount = 6;
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66667F));
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66667F));
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66667F));
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66667F));
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66667F));
            barraAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66665F));
            barraAcciones.Controls.Add(btnActualizar, 0, 0);
            barraAcciones.Controls.Add(btnComprobar, 1, 0);
            barraAcciones.Controls.Add(btnSubir, 2, 0);
            barraAcciones.Controls.Add(btnAbrirCarpeta, 3, 0);
            barraAcciones.Controls.Add(btnCambiarRama, 4, 0);
            barraAcciones.Controls.Add(btnDescartar, 5, 0);
            barraAcciones.Location = new Point(17, 94);
            barraAcciones.Margin = new Padding(0);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.RowCount = 1;
            barraAcciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            barraAcciones.Size = new Size(1006, 36);
            barraAcciones.TabIndex = 0;
            // 
            // panelRepositorios
            // 
            panelRepositorios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelRepositorios.BorderStyle = BorderStyle.FixedSingle;
            panelRepositorios.Controls.Add(lblRepositorios);
            panelRepositorios.Controls.Add(listaRepositorios);
            panelRepositorios.Controls.Add(btnAgregarRepositorio);
            panelRepositorios.Controls.Add(btnQuitarRepositorio);
            panelRepositorios.Location = new Point(17, 160);
            panelRepositorios.Name = "panelRepositorios";
            panelRepositorios.Size = new Size(187, 447);
            panelRepositorios.TabIndex = 41;
            // 
            // lblRepositorios
            // 
            lblRepositorios.AutoSize = true;
            lblRepositorios.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRepositorios.Location = new Point(9, 9);
            lblRepositorios.Name = "lblRepositorios";
            lblRepositorios.Size = new Size(92, 15);
            lblRepositorios.TabIndex = 0;
            lblRepositorios.Text = "REPOSITORIOS";
            // 
            // listaRepositorios
            // 
            listaRepositorios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listaRepositorios.ContextMenuStrip = menuRepositorios;
            listaRepositorios.FormattingEnabled = true;
            listaRepositorios.IntegralHeight = false;
            listaRepositorios.ItemHeight = 15;
            listaRepositorios.Location = new Point(7, 31);
            listaRepositorios.Name = "listaRepositorios";
            listaRepositorios.Size = new Size(171, 373);
            listaRepositorios.TabIndex = 42;
            listaRepositorios.SelectedIndexChanged += listaRepositorios_SelectedIndexChanged;
            // 
            // btnAgregarRepositorio
            // 
            btnAgregarRepositorio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarRepositorio.Location = new Point(7, 411);
            btnAgregarRepositorio.Name = "btnAgregarRepositorio";
            btnAgregarRepositorio.Size = new Size(82, 27);
            btnAgregarRepositorio.TabIndex = 43;
            btnAgregarRepositorio.Text = "+ Añadir";
            btnAgregarRepositorio.UseVisualStyleBackColor = false;
            btnAgregarRepositorio.Click += btnAgregarRepositorio_Click;
            // 
            // btnQuitarRepositorio
            // 
            btnQuitarRepositorio.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitarRepositorio.Location = new Point(96, 411);
            btnQuitarRepositorio.Name = "btnQuitarRepositorio";
            btnQuitarRepositorio.Size = new Size(82, 27);
            btnQuitarRepositorio.TabIndex = 44;
            btnQuitarRepositorio.Text = "− Quitar";
            btnQuitarRepositorio.UseVisualStyleBackColor = false;
            btnQuitarRepositorio.Click += btnQuitarRepositorio_Click;
            // 
            // separadorRepositorios
            // 
            separadorRepositorios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            separadorRepositorios.BackColor = Color.FromArgb(208, 216, 226);
            separadorRepositorios.Cursor = Cursors.VSplit;
            separadorRepositorios.Location = new Point(205, 160);
            separadorRepositorios.Name = "separadorRepositorios";
            separadorRepositorios.Size = new Size(6, 447);
            separadorRepositorios.TabIndex = 47;
            separadorRepositorios.DoubleClick += separadorRepositorios_DoubleClick;
            separadorRepositorios.MouseDown += separadorRepositorios_MouseDown;
            separadorRepositorios.MouseMove += separadorRepositorios_MouseMove;
            separadorRepositorios.MouseUp += separadorRepositorios_MouseUp;
            // 
            // tabsRepositorios
            // 
            tabsRepositorios.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tabsRepositorios.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabsRepositorios.Location = new Point(212, 160);
            tabsRepositorios.Name = "tabsRepositorios";
            tabsRepositorios.SelectedIndex = 0;
            tabsRepositorios.ShowToolTips = true;
            tabsRepositorios.Size = new Size(805, 29);
            tabsRepositorios.TabIndex = 45;
            tabsRepositorios.DrawItem += tabsRepositorios_DrawItem;
            tabsRepositorios.SelectedIndexChanged += tabsRepositorios_SelectedIndexChanged;
            // 
            // tabRepositorio1
            // 
            tabRepositorio1.Location = new Point(0, 0);
            tabRepositorio1.Name = "tabRepositorio1";
            tabRepositorio1.Size = new Size(200, 100);
            tabRepositorio1.TabIndex = 0;
            tabRepositorio1.Text = "Repositorio 1";
            // 
            // tabRepositorio2
            // 
            tabRepositorio2.Location = new Point(0, 0);
            tabRepositorio2.Name = "tabRepositorio2";
            tabRepositorio2.Size = new Size(200, 100);
            tabRepositorio2.TabIndex = 0;
            tabRepositorio2.Text = "Repositorio 2";
            // 
            // tabRepositorio3
            // 
            tabRepositorio3.Location = new Point(0, 0);
            tabRepositorio3.Name = "tabRepositorio3";
            tabRepositorio3.Size = new Size(200, 100);
            tabRepositorio3.TabIndex = 0;
            tabRepositorio3.Text = "Repositorio 3";
            // 
            // tabRepositorio4
            // 
            tabRepositorio4.Location = new Point(0, 0);
            tabRepositorio4.Name = "tabRepositorio4";
            tabRepositorio4.Size = new Size(200, 100);
            tabRepositorio4.TabIndex = 0;
            tabRepositorio4.Text = "Repositorio 4";
            // 
            // tabRepositorio5
            // 
            tabRepositorio5.Location = new Point(0, 0);
            tabRepositorio5.Name = "tabRepositorio5";
            tabRepositorio5.Size = new Size(200, 100);
            tabRepositorio5.TabIndex = 0;
            tabRepositorio5.Text = "Repositorio 5";
            // 
            // tabRepositorio6
            // 
            tabRepositorio6.Location = new Point(0, 0);
            tabRepositorio6.Name = "tabRepositorio6";
            tabRepositorio6.Size = new Size(200, 100);
            tabRepositorio6.TabIndex = 0;
            tabRepositorio6.Text = "Repositorio 6";
            // 
            // FrmAOgodot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 248, 251);
            ClientSize = new Size(1040, 650);
            Controls.Add(panelToast);
            Controls.Add(panelRepositorios);
            Controls.Add(separadorRepositorios);
            Controls.Add(tabsRepositorios);
            Controls.Add(barraAcciones);
            Controls.Add(lblAppName);
            Controls.Add(lblAppSubtitle);
            Controls.Add(lblRepoCaption);
            Controls.Add(lblRepoActual);
            Controls.Add(lineaCabecera);
            Controls.Add(lblActividad);
            Controls.Add(lblActividadHelp);
            Controls.Add(btnCancelarOperacion);
            Controls.Add(lineaActividad);
            Controls.Add(tabsActividad);
            Controls.Add(progressBar1);
            Controls.Add(lblEstado);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            MinimumSize = new Size(900, 570);
            Name = "FrmAOgodot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AOUpdate · Gestor Git";
            FormClosing += FrmAOgodot_FormClosing;
            Resize += FrmAOgodot_ResizeDisposicion;
            tabsActividad.ResumeLayout(false);
            tabCambios.ResumeLayout(false);
            tabHistorial.ResumeLayout(false);
            tabConsola.ResumeLayout(false);
            tabConsola.PerformLayout();
            menuActividad.ResumeLayout(false);
            menuRepositorios.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelToast.ResumeLayout(false);
            barraAcciones.ResumeLayout(false);
            panelRepositorios.ResumeLayout(false);
            panelRepositorios.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label lblAppName;
        private Label lblAppSubtitle;
        private Label lblRepoCaption;
        private Label lblRepoActual;
        private Label lblActividad;
        private Label lblActividadHelp;
        private Panel lineaCabecera;
        private Panel lineaActividad;
        private TableLayoutPanel barraAcciones;
        private Button btnSubir;
        private Button btnCambiarRama;
        private Button btnCancelarOperacion;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnComprobar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnDescartar;
        private System.Windows.Forms.Button btnAbrirCarpeta;
        private System.Windows.Forms.Timer timerAbrir;
        private System.Windows.Forms.ProgressBar progressBar1;
        private TabControl tabsActividad;
        private TabPage tabCambios;
        private TabPage tabHistorial;
        private TabPage tabConsola;
        private TabPage tabGraficaCommits;
        private ListView lvHistorial;
        private ColumnHeader colHistorialSha;
        private ColumnHeader colHistorialFecha;
        private ColumnHeader colHistorialMensaje;
        private TextBox txtConsola;
        private ContextMenuStrip menuActividad;
        private ToolStripMenuItem menuDesacoplarConsola;
        private ContextMenuStrip menuRepositorios;
        private ToolStripMenuItem menuAbrirCarpetaRepositorio;
        private System.Windows.Forms.ListView lvCambios;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ImageList imageList1;

        private MenuStrip menuStrip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabelFecha;
        private ToolStripStatusLabel toolStripStatusLabelRepo;
        private ToolStripStatusLabel toolStripStatusLabelRama;
        private ToolStripStatusLabel toolStripStatusLabelCambios;
        private ToolStripStatusLabel toolStripStatusLabelVersion;
        private System.Windows.Forms.Timer timerFecha;
        private System.Windows.Forms.Timer timerToast;
        private Panel panelToast;
        private Label lblToast;
        private Button btnCerrarToast;
        private ToolStripStatusLabel toolStripStatusLabelOperacion;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem abrirCarpetaDelRepoToolStripMenuItem;
        private ToolStripMenuItem elegirRutaDelRepoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem gitToolStripMenuItem;
        private ToolStripMenuItem comprobarCambiosToolStripMenuItem;
        private ToolStripMenuItem actualizarAOToolStripMenuItem;
        private ToolStripMenuItem refrescarEstadoToolStripMenuItem;
        private ToolStripMenuItem descartarCambiosLocalesToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem cambiarRamaToolStripMenuItem;
        private ToolStripMenuItem verCommitsNuevosToolStripMenuItem;
        private ToolStripMenuItem verCommitsRecientesToolStripMenuItem;
        private ToolStripMenuItem verDiffToolStripMenuItem;
        private ToolStripMenuItem gestionarStashToolStripMenuItem;
        private ToolStripMenuItem gestionarTagsToolStripMenuItem;
        private ToolStripMenuItem resolverConflictosToolStripMenuItem;
        private ToolStripMenuItem gestionarGitLabToolStripMenuItem;
        private ToolStripMenuItem gestionarBitbucketToolStripMenuItem;
        private ToolStripMenuItem gestionarActionsToolStripMenuItem;
        private ToolStripMenuItem gestionarReleasesToolStripMenuItem;
        private ToolStripMenuItem gestionarLabelsToolStripMenuItem;
        private ToolStripMenuItem gestionarIssuesToolStripMenuItem;
        private ToolStripMenuItem solicitudesRevisionToolStripMenuItem;
        private ToolStripMenuItem estadisticasRepositorioToolStripMenuItem;
        private ToolStripSeparator toolStripSeparatorGitHub;
        private ToolStripMenuItem crearRepoEnGitHubToolStripMenuItem;
        private ToolStripMenuItem publicarProyectoToolStripMenuItem;
        private ToolStripMenuItem herramientasToolStripMenuItem;
        private ToolStripMenuItem gestionarPluginsToolStripMenuItem;
        private ToolStripMenuItem verLogsToolStripMenuItem;
        private ToolStripMenuItem auditoriaGitToolStripMenuItem;
        private ToolStripMenuItem analizarCodigoToolStripMenuItem;
        private ToolStripMenuItem limpiarLogsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem comfiguraciònAvanzadaToolStripMenuItem;
        private ToolStripMenuItem aparienciaToolStripMenuItem;
        private ToolStripMenuItem iconosModernosToolStripMenuItem;
        private ToolStripMenuItem editarColorAcentoToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem cambiarTemaRapidoToolStripMenuItem;
        private ToolStripMenuItem manualToolStripMenuItem;
        private ToolStripMenuItem buscarActualizacionesToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem;
        private ToolStripMenuItem abrirGitHubDelProyectoToolStripMenuItem;
        private ToolStripMenuItem subirCambiosToolStripMenuItem;
        private Panel panelRepositorios;
        private Panel separadorRepositorios;
        private Label lblRepositorios;
        private ListBox listaRepositorios;
        private Button btnAgregarRepositorio;
        private Button btnQuitarRepositorio;
        private TabControl tabsRepositorios;
        private TabPage tabRepositorio1;
        private TabPage tabRepositorio2;
        private TabPage tabRepositorio3;
        private TabPage tabRepositorio4;
        private TabPage tabRepositorio5;
        private TabPage tabRepositorio6;

    }
}

