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
            lvCambios = new ListView();
            columnHeader1 = new ColumnHeader();
            imageList1 = new ImageList(components);
            menuStrip1 = new MenuStrip();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabelFecha = new ToolStripStatusLabel();
            toolStripStatusLabelRepo = new ToolStripStatusLabel();
            toolStripStatusLabelVersion = new ToolStripStatusLabel();
            timerFecha = new System.Windows.Forms.Timer(components);
            archivoToolStripMenuItem = new ToolStripMenuItem();
            abrirCarpetaDelRepoToolStripMenuItem = new ToolStripMenuItem();
            elegirRutaDelRepoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            gitToolStripMenuItem = new ToolStripMenuItem();
            comprobarCambiosToolStripMenuItem = new ToolStripMenuItem();
            subirCambiosToolStripMenuItem = new ToolStripMenuItem();
            actualizarAOToolStripMenuItem = new ToolStripMenuItem();
            descartarCambiosLocalesToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            cambiarRamaToolStripMenuItem = new ToolStripMenuItem();
            verCommitsNuevosToolStripMenuItem = new ToolStripMenuItem();
            verCommitsRecientesToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparatorGitHub = new ToolStripSeparator();
            crearRepoEnGitHubToolStripMenuItem = new ToolStripMenuItem();
            herramientasToolStripMenuItem = new ToolStripMenuItem();
            verLogsToolStripMenuItem = new ToolStripMenuItem();
            limpiarLogsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            comfiguraciònAvanzadaToolStripMenuItem = new ToolStripMenuItem();
            aparienciaToolStripMenuItem = new ToolStripMenuItem();
            modoClaroToolStripMenuItem = new ToolStripMenuItem();
            modoOscuroToolStripMenuItem = new ToolStripMenuItem();
            iconosModernosToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem = new ToolStripMenuItem();
            abrirGitHubDelProyectoToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(729, 519);
            btnActualizar.Margin = new Padding(3, 4, 3, 4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(147, 50);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "Actualizar AO";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Visible = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnComprobar
            // 
            btnComprobar.Location = new Point(524, 512);
            btnComprobar.Margin = new Padding(3, 4, 3, 4);
            btnComprobar.Name = "btnComprobar";
            btnComprobar.Size = new Size(198, 56);
            btnComprobar.TabIndex = 2;
            btnComprobar.Text = "Comprobar Cambios";
            btnComprobar.UseVisualStyleBackColor = true;
            btnComprobar.Visible = false;
            btnComprobar.Click += btnComprobar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.Black;
            lblEstado.Location = new Point(18, 504);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 25);
            lblEstado.TabIndex = 3;
            lblEstado.Visible = false;
            // 
            // btnDescartar
            // 
            btnDescartar.Location = new Point(326, 512);
            btnDescartar.Margin = new Padding(3, 4, 3, 4);
            btnDescartar.Name = "btnDescartar";
            btnDescartar.Size = new Size(182, 56);
            btnDescartar.TabIndex = 4;
            btnDescartar.Text = "Descartar cambios";
            btnDescartar.UseVisualStyleBackColor = true;
            btnDescartar.Visible = false;
            btnDescartar.Click += btnDescartar_Click;
            // 
            // btnAbrirCarpeta
            // 
            btnAbrirCarpeta.Location = new Point(143, 510);
            btnAbrirCarpeta.Margin = new Padding(3, 4, 3, 4);
            btnAbrirCarpeta.Name = "btnAbrirCarpeta";
            btnAbrirCarpeta.Size = new Size(167, 59);
            btnAbrirCarpeta.TabIndex = 5;
            btnAbrirCarpeta.Text = "Abrir carpeta";
            btnAbrirCarpeta.UseVisualStyleBackColor = true;
            btnAbrirCarpeta.Visible = false;
            btnAbrirCarpeta.Click += btnAbrirCarpeta_Click;
            // 
            // timerAbrir
            // 
            timerAbrir.Interval = 300;
            timerAbrir.Tick += timerAbrir_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(13, 531);
            progressBar1.Margin = new Padding(3, 4, 3, 4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(859, 29);
            progressBar1.TabIndex = 8;
            progressBar1.Visible = false;
            // 
            // lvCambios
            // 
            lvCambios.BorderStyle = BorderStyle.FixedSingle;
            lvCambios.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            lvCambios.FullRowSelect = true;
            lvCambios.HeaderStyle = ColumnHeaderStyle.None;
            lvCambios.Location = new Point(13, 52);
            lvCambios.Margin = new Padding(3, 4, 3, 4);
            lvCambios.Name = "lvCambios";
            lvCambios.Size = new Size(859, 458);
            lvCambios.SmallImageList = imageList1;
            lvCambios.TabIndex = 6;
            lvCambios.UseCompatibleStateImageBehavior = false;
            lvCambios.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "";
            columnHeader1.Width = 600;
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
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(16, 16);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, gitToolStripMenuItem, herramientasToolStripMenuItem, aparienciaToolStripMenuItem, ayudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Size = new Size(889, 33);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(0, 0);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelVersion, toolStripStatusLabelRepo, toolStripStatusLabelFecha });
            statusStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            statusStrip1.Location = new Point(0, 562);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(950, 22);
            statusStrip1.TabIndex = 9;
            statusStrip1.Text = "statusStrip1";
            statusStrip1.BackColor = SystemColors.Control;
            statusStrip1.RenderMode = ToolStripRenderMode.System;
            statusStrip1.ShowItemToolTips = false;
            statusStrip1.Stretch = false;
            // 
            // toolStripStatusLabelFecha
            // 
            toolStripStatusLabelFecha.Name = "toolStripStatusLabelFecha";
            toolStripStatusLabelFecha.Size = new Size(0, 17);
            toolStripStatusLabelFecha.Spring = true;
            toolStripStatusLabelFecha.Text = "";
            toolStripStatusLabelFecha.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabelRepo
            // 
            toolStripStatusLabelRepo.Name = "toolStripStatusLabelRepo";
            toolStripStatusLabelRepo.Size = new Size(180, 17);
            toolStripStatusLabelRepo.Spring = false;
            toolStripStatusLabelRepo.Text = "Repo: No configurado";
            // 
            // toolStripStatusLabelVersion
            // 
            toolStripStatusLabelVersion.Name = "toolStripStatusLabelVersion";
            toolStripStatusLabelVersion.Size = new Size(150, 17);
            toolStripStatusLabelVersion.Spring = false;
            toolStripStatusLabelVersion.Text = "v1.0.1";
            toolStripStatusLabelVersion.TextAlign = ContentAlignment.MiddleRight;
            toolStripStatusLabelVersion.ForeColor = SystemColors.ControlText;
            toolStripStatusLabelVersion.Alignment = ToolStripItemAlignment.Right;
            // 
            // timerFecha
            // 
            timerFecha.Enabled = true;
            timerFecha.Interval = 1000;
            timerFecha.Tick += timerFecha_Tick;
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirCarpetaDelRepoToolStripMenuItem, elegirRutaDelRepoToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(88, 29);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // abrirCarpetaDelRepoToolStripMenuItem
            // 
            abrirCarpetaDelRepoToolStripMenuItem.Name = "abrirCarpetaDelRepoToolStripMenuItem";
            abrirCarpetaDelRepoToolStripMenuItem.Size = new Size(287, 34);
            abrirCarpetaDelRepoToolStripMenuItem.Text = "Abrir carpeta del repo";
            abrirCarpetaDelRepoToolStripMenuItem.Click += abrirCarpetaToolStripMenuItem_Click;
            // 
            // elegirRutaDelRepoToolStripMenuItem
            // 
            elegirRutaDelRepoToolStripMenuItem.Name = "elegirRutaDelRepoToolStripMenuItem";
            elegirRutaDelRepoToolStripMenuItem.Size = new Size(287, 34);
            elegirRutaDelRepoToolStripMenuItem.Text = "Elegir ruta del repo";
            elegirRutaDelRepoToolStripMenuItem.Click += abrirCarpetaDelRepoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(287, 34);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // gitToolStripMenuItem
            // 
            gitToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { comprobarCambiosToolStripMenuItem, subirCambiosToolStripMenuItem, actualizarAOToolStripMenuItem, descartarCambiosLocalesToolStripMenuItem, toolStripSeparator1, cambiarRamaToolStripMenuItem, verCommitsNuevosToolStripMenuItem, verCommitsRecientesToolStripMenuItem, toolStripSeparatorGitHub, crearRepoEnGitHubToolStripMenuItem });
            gitToolStripMenuItem.Name = "gitToolStripMenuItem";
            gitToolStripMenuItem.Size = new Size(50, 29);
            gitToolStripMenuItem.Text = "Git";
            // 
            // comprobarCambiosToolStripMenuItem
            // 
            comprobarCambiosToolStripMenuItem.Name = "comprobarCambiosToolStripMenuItem";
            comprobarCambiosToolStripMenuItem.Size = new Size(325, 34);
            comprobarCambiosToolStripMenuItem.Text = "Comprobar Cambios";
            comprobarCambiosToolStripMenuItem.Click += comprobarCambiosToolStripMenuItem_Click;
            // 
            // subirCambiosToolStripMenuItem
            // 
            subirCambiosToolStripMenuItem.Name = "subirCambiosToolStripMenuItem";
            subirCambiosToolStripMenuItem.Size = new Size(325, 34);
            subirCambiosToolStripMenuItem.Text = "Subir Cambios";
            subirCambiosToolStripMenuItem.ImageIndex = 0;
            subirCambiosToolStripMenuItem.Click += subirCambiosToolStripMenuItem_Click;
            // 
            // actualizarAOToolStripMenuItem
            // 
            actualizarAOToolStripMenuItem.Name = "actualizarAOToolStripMenuItem";
            actualizarAOToolStripMenuItem.Size = new Size(325, 34);
            actualizarAOToolStripMenuItem.Text = "Actualizar AO";
            actualizarAOToolStripMenuItem.Click += btnActualizar_Click;
            // 
            // descartarCambiosLocalesToolStripMenuItem
            // 
            descartarCambiosLocalesToolStripMenuItem.Name = "descartarCambiosLocalesToolStripMenuItem";
            descartarCambiosLocalesToolStripMenuItem.Size = new Size(325, 34);
            descartarCambiosLocalesToolStripMenuItem.Text = "Descartar Cambios Locales";
            descartarCambiosLocalesToolStripMenuItem.Click += descartarCambiosLocalesToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(322, 6);
            // 
            // cambiarRamaToolStripMenuItem
            // 
            cambiarRamaToolStripMenuItem.Name = "cambiarRamaToolStripMenuItem";
            cambiarRamaToolStripMenuItem.Size = new Size(325, 34);
            cambiarRamaToolStripMenuItem.Text = "Cambiar Rama";
            cambiarRamaToolStripMenuItem.Click += cambiarDeRamaToolStripMenuItem_Click;
            // 
            // verCommitsNuevosToolStripMenuItem
            // 
            verCommitsNuevosToolStripMenuItem.Name = "verCommitsNuevosToolStripMenuItem";
            verCommitsNuevosToolStripMenuItem.Size = new Size(325, 34);
            verCommitsNuevosToolStripMenuItem.Text = "Ver Commits nuevos";
            verCommitsNuevosToolStripMenuItem.Click += verCommitsNuevosToolStripMenuItem_Click;
            // 
            // verCommitsRecientesToolStripMenuItem
            // 
            verCommitsRecientesToolStripMenuItem.Name = "verCommitsRecientesToolStripMenuItem";
            verCommitsRecientesToolStripMenuItem.Size = new Size(325, 34);
            verCommitsRecientesToolStripMenuItem.Text = "Ver Commits Recientes";
            verCommitsRecientesToolStripMenuItem.ImageIndex = 5;
            verCommitsRecientesToolStripMenuItem.Click += verCommitsRecientesToolStripMenuItem_Click;
            // 
            // toolStripSeparatorGitHub
            // 
            toolStripSeparatorGitHub.Name = "toolStripSeparatorGitHub";
            toolStripSeparatorGitHub.Size = new Size(322, 6);
            // 
            // crearRepoEnGitHubToolStripMenuItem
            // 
            crearRepoEnGitHubToolStripMenuItem.Name = "crearRepoEnGitHubToolStripMenuItem";
            crearRepoEnGitHubToolStripMenuItem.Size = new Size(325, 34);
            crearRepoEnGitHubToolStripMenuItem.Text = "Crear repo en GitHub...";
            crearRepoEnGitHubToolStripMenuItem.Click += crearRepoEnGitHubToolStripMenuItem_Click;
            // 
            // herramientasToolStripMenuItem
            // 
            herramientasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { verLogsToolStripMenuItem, limpiarLogsToolStripMenuItem, toolStripSeparator2, comfiguraciònAvanzadaToolStripMenuItem });
            herramientasToolStripMenuItem.Name = "herramientasToolStripMenuItem";
            herramientasToolStripMenuItem.Size = new Size(133, 29);
            herramientasToolStripMenuItem.Text = "Herramientas";
            // 
            // verLogsToolStripMenuItem
            // 
            verLogsToolStripMenuItem.Name = "verLogsToolStripMenuItem";
            verLogsToolStripMenuItem.Size = new Size(325, 34);
            verLogsToolStripMenuItem.Text = "Ver Logs";
            verLogsToolStripMenuItem.Click += verLogsToolStripMenuItem_Click;
            // 
            // limpiarLogsToolStripMenuItem
            // 
            limpiarLogsToolStripMenuItem.Name = "limpiarLogsToolStripMenuItem";
            limpiarLogsToolStripMenuItem.Size = new Size(325, 34);
            limpiarLogsToolStripMenuItem.Text = "Limpiar Logs";
            limpiarLogsToolStripMenuItem.Click += limpiarLogsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(322, 6);
            // 
            // comfiguraciònAvanzadaToolStripMenuItem
            // 
            comfiguraciònAvanzadaToolStripMenuItem.Name = "comfiguraciònAvanzadaToolStripMenuItem";
            comfiguraciònAvanzadaToolStripMenuItem.Size = new Size(325, 34);
            comfiguraciònAvanzadaToolStripMenuItem.Text = "Comfiguraciòn Avanzada...";
            comfiguraciònAvanzadaToolStripMenuItem.Click += configuracionAvanzadaToolStripMenuItem_Click;
            // 
            // aparienciaToolStripMenuItem
            // 
            aparienciaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { modoClaroToolStripMenuItem, modoOscuroToolStripMenuItem, iconosModernosToolStripMenuItem });
            aparienciaToolStripMenuItem.Name = "aparienciaToolStripMenuItem";
            aparienciaToolStripMenuItem.Size = new Size(110, 29);
            aparienciaToolStripMenuItem.Text = "Apariencia";
            // 
            // modoClaroToolStripMenuItem
            // 
            modoClaroToolStripMenuItem.Name = "modoClaroToolStripMenuItem";
            modoClaroToolStripMenuItem.Size = new Size(254, 34);
            modoClaroToolStripMenuItem.Text = "Modo Claro";
            modoClaroToolStripMenuItem.Click += modoClaroToolStripMenuItem_Click;
            // 
            // modoOscuroToolStripMenuItem
            // 
            modoOscuroToolStripMenuItem.Name = "modoOscuroToolStripMenuItem";
            modoOscuroToolStripMenuItem.Size = new Size(254, 34);
            modoOscuroToolStripMenuItem.Text = "Modo Oscuro";
            modoOscuroToolStripMenuItem.Click += modoOscuroToolStripMenuItem_Click;
            // 
            // iconosModernosToolStripMenuItem
            // 
            iconosModernosToolStripMenuItem.Name = "iconosModernosToolStripMenuItem";
            iconosModernosToolStripMenuItem.Size = new Size(254, 34);
            iconosModernosToolStripMenuItem.Text = "Iconos Modernos";
            iconosModernosToolStripMenuItem.Click += iconosModernosToolStripMenuItem_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { acercaDeToolStripMenuItem, abrirGitHubDelProyectoToolStripMenuItem });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(79, 29);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem
            // 
            acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            acercaDeToolStripMenuItem.Size = new Size(319, 34);
            acercaDeToolStripMenuItem.Text = "Acerca de...";
            acercaDeToolStripMenuItem.Click += acercaDeToolStripMenuItem_Click;
            // 
            // abrirGitHubDelProyectoToolStripMenuItem
            // 
            abrirGitHubDelProyectoToolStripMenuItem.Name = "abrirGitHubDelProyectoToolStripMenuItem";
            abrirGitHubDelProyectoToolStripMenuItem.Size = new Size(319, 34);
            abrirGitHubDelProyectoToolStripMenuItem.Text = "Abrir GitHub del proyecto";
            abrirGitHubDelProyectoToolStripMenuItem.Click += abrirGitHubToolStripMenuItem_Click;
            // 
            // FrmAOgodot
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 584);
            Controls.Add(lvCambios);
            Controls.Add(progressBar1);
            Controls.Add(btnAbrirCarpeta);
            Controls.Add(btnDescartar);
            Controls.Add(lblEstado);
            Controls.Add(btnComprobar);
            Controls.Add(btnActualizar);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmAOgodot";
            Text = "Actualizar Repositorio";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnComprobar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnDescartar;
        private System.Windows.Forms.Button btnAbrirCarpeta;
        private System.Windows.Forms.Timer timerAbrir;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ListView lvCambios;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ImageList imageList1;

        private MenuStrip menuStrip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabelFecha;
        private ToolStripStatusLabel toolStripStatusLabelRepo;
        private ToolStripStatusLabel toolStripStatusLabelVersion;
        private System.Windows.Forms.Timer timerFecha;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem abrirCarpetaDelRepoToolStripMenuItem;
        private ToolStripMenuItem elegirRutaDelRepoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem gitToolStripMenuItem;
        private ToolStripMenuItem comprobarCambiosToolStripMenuItem;
        private ToolStripMenuItem actualizarAOToolStripMenuItem;
        private ToolStripMenuItem descartarCambiosLocalesToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem cambiarRamaToolStripMenuItem;
        private ToolStripMenuItem verCommitsNuevosToolStripMenuItem;
        private ToolStripSeparator toolStripSeparatorGitHub;
        private ToolStripMenuItem crearRepoEnGitHubToolStripMenuItem;
        private ToolStripMenuItem herramientasToolStripMenuItem;
        private ToolStripMenuItem verLogsToolStripMenuItem;
        private ToolStripMenuItem limpiarLogsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem comfiguraciònAvanzadaToolStripMenuItem;
        private ToolStripMenuItem aparienciaToolStripMenuItem;
        private ToolStripMenuItem modoClaroToolStripMenuItem;
        private ToolStripMenuItem modoOscuroToolStripMenuItem;
        private ToolStripMenuItem iconosModernosToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem;
        private ToolStripMenuItem abrirGitHubDelProyectoToolStripMenuItem;
    }
}

