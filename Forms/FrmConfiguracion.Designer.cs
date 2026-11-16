
 using System;
 using System.ComponentModel;
 using System.Drawing;
 using System.Windows.Forms;
 
 namespace AOUpdate
 {
     public partial class FrmConfiguracion
     {
         private IContainer components = null;
 
         protected override void Dispose(bool disposing)
         {
             if (disposing && (components != null))
             {
                 components.Dispose();
             }
             base.Dispose(disposing);
         }

        private GroupBox grpRepositorio;
        private GroupBox grpApariencia;
        private GroupBox grpRegistro;
        private GroupBox grpSeguridad;
        private GroupBox grpExplorador;
        private Label lblExplorador;
        private Button btnActivarContexto;
        private Button btnDesactivarContexto;
        private Label lblNotaSeguridad;
        private Label lblIntro;
        private Panel panelFooter;

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmConfiguracion));
            lblRuta = new Label();
            txtRutaRepo = new TextBox();
            btnExaminar = new Button();
            lblRama = new Label();
            cmbRamaPorDefecto = new ComboBox();
            chkModoOscuro = new CheckBox();
            chkIconosModernos = new CheckBox();
            chkLogsEnTiempoReal = new CheckBox();
            chkAutoScroll = new CheckBox();
            chkConfirmarDestructivos = new CheckBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            grpRepositorio = new GroupBox();
            grpApariencia = new GroupBox();
            grpRegistro = new GroupBox();
            grpSeguridad = new GroupBox();
            grpExplorador = new GroupBox();
            lblExplorador = new Label();
            btnActivarContexto = new Button();
            btnDesactivarContexto = new Button();
            lblNotaSeguridad = new Label();
            lblIntro = new Label();
            panelFooter = new Panel();
            grpRepositorio.SuspendLayout();
            grpApariencia.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpSeguridad.SuspendLayout();
            grpExplorador.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblRuta
            // 
            lblRuta.AutoSize = true;
            lblRuta.Font = new Font("Segoe UI", 9F);
            lblRuta.Location = new Point(13, 22);
            lblRuta.Margin = new Padding(2, 0, 2, 0);
            lblRuta.Name = "lblRuta";
            lblRuta.Size = new Size(110, 15);
            lblRuta.TabIndex = 0;
            lblRuta.Text = "Ruta del repositorio";
            // 
            // txtRutaRepo
            // 
            txtRutaRepo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRutaRepo.Font = new Font("Segoe UI", 9F);
            txtRutaRepo.Location = new Point(13, 38);
            txtRutaRepo.Margin = new Padding(2, 2, 2, 2);
            txtRutaRepo.Name = "txtRutaRepo";
            txtRutaRepo.Size = new Size(343, 23);
            txtRutaRepo.TabIndex = 1;
            // 
            // btnExaminar
            // 
            btnExaminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExaminar.Font = new Font("Segoe UI", 9F);
            btnExaminar.Location = new Point(360, 38);
            btnExaminar.Margin = new Padding(2, 2, 2, 2);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(40, 23);
            btnExaminar.TabIndex = 2;
            btnExaminar.Text = "...";
            btnExaminar.UseVisualStyleBackColor = true;
            btnExaminar.Click += BtnExaminar_Click;
            // 
            // lblRama
            // 
            lblRama.AutoSize = true;
            lblRama.Font = new Font("Segoe UI", 9F);
            lblRama.Location = new Point(13, 64);
            lblRama.Margin = new Padding(2, 0, 2, 0);
            lblRama.Name = "lblRama";
            lblRama.Size = new Size(101, 15);
            lblRama.TabIndex = 3;
            lblRama.Text = "Rama por defecto";
            // 
            // cmbRamaPorDefecto
            // 
            cmbRamaPorDefecto.Font = new Font("Segoe UI", 9F);
            cmbRamaPorDefecto.FormattingEnabled = true;
            cmbRamaPorDefecto.Items.AddRange(new object[] { "main", "aolibre" });
            cmbRamaPorDefecto.Location = new Point(13, 79);
            cmbRamaPorDefecto.Margin = new Padding(2, 2, 2, 2);
            cmbRamaPorDefecto.Name = "cmbRamaPorDefecto";
            cmbRamaPorDefecto.Size = new Size(176, 23);
            cmbRamaPorDefecto.TabIndex = 4;
            // 
            // chkModoOscuro
            // 
            chkModoOscuro.AutoSize = true;
            chkModoOscuro.Font = new Font("Segoe UI", 9F);
            chkModoOscuro.Location = new Point(13, 23);
            chkModoOscuro.Margin = new Padding(2, 2, 2, 2);
            chkModoOscuro.Name = "chkModoOscuro";
            chkModoOscuro.Size = new Size(97, 19);
            chkModoOscuro.TabIndex = 0;
            chkModoOscuro.Text = "Modo oscuro";
            chkModoOscuro.UseVisualStyleBackColor = true;
            // 
            // chkIconosModernos
            // 
            chkIconosModernos.AutoSize = true;
            chkIconosModernos.Font = new Font("Segoe UI", 9F);
            chkIconosModernos.Location = new Point(178, 23);
            chkIconosModernos.Margin = new Padding(2, 2, 2, 2);
            chkIconosModernos.Name = "chkIconosModernos";
            chkIconosModernos.Size = new Size(118, 19);
            chkIconosModernos.TabIndex = 1;
            chkIconosModernos.Text = "Iconos modernos";
            chkIconosModernos.UseVisualStyleBackColor = true;
            // 
            // chkLogsEnTiempoReal
            // 
            chkLogsEnTiempoReal.AutoSize = true;
            chkLogsEnTiempoReal.Font = new Font("Segoe UI", 9F);
            chkLogsEnTiempoReal.Location = new Point(13, 21);
            chkLogsEnTiempoReal.Margin = new Padding(2, 2, 2, 2);
            chkLogsEnTiempoReal.Name = "chkLogsEnTiempoReal";
            chkLogsEnTiempoReal.Size = new Size(130, 19);
            chkLogsEnTiempoReal.TabIndex = 0;
            chkLogsEnTiempoReal.Text = "Logs en tiempo real";
            chkLogsEnTiempoReal.UseVisualStyleBackColor = true;
            // 
            // chkAutoScroll
            // 
            chkAutoScroll.AutoSize = true;
            chkAutoScroll.Font = new Font("Segoe UI", 9F);
            chkAutoScroll.Location = new Point(178, 21);
            chkAutoScroll.Margin = new Padding(2, 2, 2, 2);
            chkAutoScroll.Name = "chkAutoScroll";
            chkAutoScroll.Size = new Size(126, 19);
            chkAutoScroll.TabIndex = 1;
            chkAutoScroll.Text = "Auto-scroll en logs";
            chkAutoScroll.UseVisualStyleBackColor = true;
            // 
            // chkConfirmarDestructivos
            // 
            chkConfirmarDestructivos.AutoSize = true;
            chkConfirmarDestructivos.Font = new Font("Segoe UI", 9F);
            chkConfirmarDestructivos.Location = new Point(13, 20);
            chkConfirmarDestructivos.Margin = new Padding(2, 2, 2, 2);
            chkConfirmarDestructivos.Name = "chkConfirmarDestructivos";
            chkConfirmarDestructivos.Size = new Size(195, 19);
            chkConfirmarDestructivos.TabIndex = 0;
            chkConfirmarDestructivos.Text = "Confirmar acciones destructivas";
            chkConfirmarDestructivos.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(48, 116, 189);
            btnGuardar.DialogResult = DialogResult.OK;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(274, 10);
            btnGuardar.Margin = new Padding(2, 2, 2, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(74, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(356, 10);
            btnCancelar.Margin = new Padding(2, 2, 2, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(74, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // grpRepositorio
            // 
            grpRepositorio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpRepositorio.Controls.Add(lblRuta);
            grpRepositorio.Controls.Add(txtRutaRepo);
            grpRepositorio.Controls.Add(btnExaminar);
            grpRepositorio.Controls.Add(lblRama);
            grpRepositorio.Controls.Add(cmbRamaPorDefecto);
            grpRepositorio.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpRepositorio.ForeColor = Color.FromArgb(32, 64, 94);
            grpRepositorio.Location = new Point(17, 40);
            grpRepositorio.Margin = new Padding(2, 2, 2, 2);
            grpRepositorio.Name = "grpRepositorio";
            grpRepositorio.Padding = new Padding(8, 7, 8, 7);
            grpRepositorio.Size = new Size(414, 108);
            grpRepositorio.TabIndex = 1;
            grpRepositorio.TabStop = false;
            grpRepositorio.Text = "Repositorio Git";
            // 
            // grpApariencia
            // 
            grpApariencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpApariencia.Controls.Add(chkModoOscuro);
            grpApariencia.Controls.Add(chkIconosModernos);
            grpApariencia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpApariencia.ForeColor = Color.FromArgb(32, 64, 94);
            grpApariencia.Location = new Point(17, 157);
            grpApariencia.Margin = new Padding(2, 2, 2, 2);
            grpApariencia.Name = "grpApariencia";
            grpApariencia.Padding = new Padding(2, 2, 2, 2);
            grpApariencia.Size = new Size(414, 61);
            grpApariencia.TabIndex = 2;
            grpApariencia.TabStop = false;
            grpApariencia.Text = "Apariencia";
            // 
            // grpRegistro
            // 
            grpRegistro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpRegistro.Controls.Add(chkLogsEnTiempoReal);
            grpRegistro.Controls.Add(chkAutoScroll);
            grpRegistro.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpRegistro.ForeColor = Color.FromArgb(32, 64, 94);
            grpRegistro.Location = new Point(17, 227);
            grpRegistro.Margin = new Padding(2, 2, 2, 2);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Padding = new Padding(2, 2, 2, 2);
            grpRegistro.Size = new Size(414, 61);
            grpRegistro.TabIndex = 3;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de actividad";
            // 
            // grpSeguridad
            // 
            grpSeguridad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSeguridad.Controls.Add(chkConfirmarDestructivos);
            grpSeguridad.Controls.Add(lblNotaSeguridad);
            grpSeguridad.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpSeguridad.ForeColor = Color.FromArgb(32, 64, 94);
            grpSeguridad.Location = new Point(17, 296);
            grpSeguridad.Margin = new Padding(2, 2, 2, 2);
            grpSeguridad.Name = "grpSeguridad";
            grpSeguridad.Padding = new Padding(2, 2, 2, 2);
            grpSeguridad.Size = new Size(414, 62);
            grpSeguridad.TabIndex = 4;
            grpSeguridad.TabStop = false;
            grpSeguridad.Text = "Seguridad";
            // 
            // grpExplorador — controles editables desde el diseñador de Visual Studio
            // 
            grpExplorador.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpExplorador.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpExplorador.Location = new Point(17, 366);
            grpExplorador.Name = "grpExplorador";
            grpExplorador.Size = new Size(414, 88);
            grpExplorador.TabIndex = 5;
            grpExplorador.TabStop = false;
            grpExplorador.Text = "Explorador de Windows";
            grpExplorador.Controls.Add(btnActivarContexto);
            grpExplorador.Controls.Add(btnDesactivarContexto);
            grpExplorador.Controls.Add(lblExplorador);
            lblExplorador.AutoSize = true;
            lblExplorador.Font = new Font("Segoe UI", 8.5F);
            lblExplorador.Location = new Point(13, 20);
            lblExplorador.Name = "lblExplorador";
            lblExplorador.Text = "Menú contextual: consultando...";
            lblExplorador.TabIndex = 0;
            btnActivarContexto.Font = new Font("Segoe UI", 9F);
            btnActivarContexto.Location = new Point(13, 48);
            btnActivarContexto.Name = "btnActivarContexto";
            btnActivarContexto.Size = new Size(150, 27);
            btnActivarContexto.TabIndex = 1;
            btnActivarContexto.Text = "Activar en Windows";
            btnActivarContexto.UseVisualStyleBackColor = false;
            btnActivarContexto.Click += BtnActivarContexto_Click;
            btnDesactivarContexto.Font = new Font("Segoe UI", 9F);
            btnDesactivarContexto.Location = new Point(173, 48);
            btnDesactivarContexto.Name = "btnDesactivarContexto";
            btnDesactivarContexto.Size = new Size(155, 27);
            btnDesactivarContexto.TabIndex = 2;
            btnDesactivarContexto.Text = "Desactivar";
            btnDesactivarContexto.UseVisualStyleBackColor = false;
            btnDesactivarContexto.Click += BtnDesactivarContexto_Click;
            // 
            // lblNotaSeguridad
            // 
            lblNotaSeguridad.AutoSize = true;
            lblNotaSeguridad.Font = new Font("Segoe UI", 8.5F);
            lblNotaSeguridad.ForeColor = Color.FromArgb(94, 105, 120);
            lblNotaSeguridad.Location = new Point(27, 39);
            lblNotaSeguridad.Margin = new Padding(2, 0, 2, 0);
            lblNotaSeguridad.Name = "lblNotaSeguridad";
            lblNotaSeguridad.Size = new Size(375, 15);
            lblNotaSeguridad.TabIndex = 1;
            lblNotaSeguridad.Text = "Solicitar confirmación antes de eliminar archivos o descartar cambios.";
            // 
            // lblIntro
            // 
            lblIntro.AutoSize = true;
            lblIntro.Font = new Font("Segoe UI", 10F);
            lblIntro.ForeColor = Color.FromArgb(94, 105, 120);
            lblIntro.Location = new Point(17, 14);
            lblIntro.Margin = new Padding(2, 0, 2, 0);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new Size(413, 19);
            lblIntro.TabIndex = 0;
            lblIntro.Text = "Configura tu repositorio, la apariencia y las opciones de seguridad.";
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(237, 241, 246);
            panelFooter.Controls.Add(btnGuardar);
            panelFooter.Controls.Add(btnCancelar);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 473);
            panelFooter.Margin = new Padding(2, 2, 2, 2);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(448, 41);
            panelFooter.TabIndex = 6;
            // 
            // FrmConfiguracion
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 248, 251);
            CancelButton = btnCancelar;
            ClientSize = new Size(448, 514);
            Controls.Add(lblIntro);
            Controls.Add(grpRepositorio);
            Controls.Add(grpApariencia);
            Controls.Add(grpRegistro);
            Controls.Add(grpSeguridad);
            Controls.Add(grpExplorador);
            Controls.Add(panelFooter);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConfiguracion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración · AOUpdate";
            grpRepositorio.ResumeLayout(false);
            grpRepositorio.PerformLayout();
            grpApariencia.ResumeLayout(false);
            grpApariencia.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpSeguridad.ResumeLayout(false);
            grpExplorador.ResumeLayout(false);
            grpExplorador.PerformLayout();
            grpSeguridad.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
