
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
            lblNotaSeguridad = new Label();
            lblIntro = new Label();
            panelFooter = new Panel();
            grpRepositorio.SuspendLayout();
            grpApariencia.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpSeguridad.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblIntro
            // 
            lblIntro.AutoSize = true;
            lblIntro.Font = new Font("Segoe UI", 10F);
            lblIntro.ForeColor = Color.FromArgb(94, 105, 120);
            lblIntro.Location = new Point(24, 23);
            lblIntro.Name = "lblIntro";
            lblIntro.TabIndex = 0;
            lblIntro.Text = "Configura tu repositorio, la apariencia y las opciones de seguridad.";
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
            grpRepositorio.Location = new Point(24, 67);
            grpRepositorio.Name = "grpRepositorio";
            grpRepositorio.Padding = new Padding(12);
            grpRepositorio.Size = new Size(592, 180);
            grpRepositorio.TabIndex = 1;
            grpRepositorio.TabStop = false;
            grpRepositorio.Text = "Repositorio Git";
            // 
            // lblRuta
            // 
            lblRuta.AutoSize = true;
            lblRuta.Font = new Font("Segoe UI", 9F);
            lblRuta.Location = new Point(18, 36);
            lblRuta.Name = "lblRuta";
            lblRuta.TabIndex = 0;
            lblRuta.Text = "Ruta del repositorio";
            // 
            // txtRutaRepo
            // 
            txtRutaRepo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRutaRepo.Font = new Font("Segoe UI", 9F);
            txtRutaRepo.Location = new Point(18, 64);
            txtRutaRepo.Name = "txtRutaRepo";
            txtRutaRepo.Size = new Size(488, 27);
            txtRutaRepo.TabIndex = 1;
            // 
            // btnExaminar
            // 
            btnExaminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExaminar.Font = new Font("Segoe UI", 9F);
            btnExaminar.Location = new Point(515, 63);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(57, 29);
            btnExaminar.TabIndex = 2;
            btnExaminar.Text = "...";
            btnExaminar.UseVisualStyleBackColor = true;
            btnExaminar.Click += BtnExaminar_Click;
            // 
            // lblRama
            // 
            lblRama.AutoSize = true;
            lblRama.Font = new Font("Segoe UI", 9F);
            lblRama.Location = new Point(18, 107);
            lblRama.Name = "lblRama";
            lblRama.TabIndex = 3;
            lblRama.Text = "Rama por defecto";
            // 
            // cmbRamaPorDefecto
            // 
            cmbRamaPorDefecto.DropDownStyle = ComboBoxStyle.DropDown;
            cmbRamaPorDefecto.Font = new Font("Segoe UI", 9F);
            cmbRamaPorDefecto.FormattingEnabled = true;
            cmbRamaPorDefecto.Items.AddRange(new object[] { "main", "aolibre" });
            cmbRamaPorDefecto.Location = new Point(18, 132);
            cmbRamaPorDefecto.Name = "cmbRamaPorDefecto";
            cmbRamaPorDefecto.Size = new Size(250, 28);
            cmbRamaPorDefecto.TabIndex = 4;
            // 
            // grpApariencia
            // 
            grpApariencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpApariencia.Controls.Add(chkModoOscuro);
            grpApariencia.Controls.Add(chkIconosModernos);
            grpApariencia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpApariencia.ForeColor = Color.FromArgb(32, 64, 94);
            grpApariencia.Location = new Point(24, 261);
            grpApariencia.Name = "grpApariencia";
            grpApariencia.Size = new Size(592, 102);
            grpApariencia.TabIndex = 2;
            grpApariencia.TabStop = false;
            grpApariencia.Text = "Apariencia";
            // 
            // chkModoOscuro
            // 
            chkModoOscuro.AutoSize = true;
            chkModoOscuro.Font = new Font("Segoe UI", 9F);
            chkModoOscuro.Location = new Point(18, 38);
            chkModoOscuro.Name = "chkModoOscuro";
            chkModoOscuro.TabIndex = 0;
            chkModoOscuro.Text = "Modo oscuro";
            chkModoOscuro.UseVisualStyleBackColor = true;
            // 
            // chkIconosModernos
            // 
            chkIconosModernos.AutoSize = true;
            chkIconosModernos.Font = new Font("Segoe UI", 9F);
            chkIconosModernos.Location = new Point(254, 38);
            chkIconosModernos.Name = "chkIconosModernos";
            chkIconosModernos.TabIndex = 1;
            chkIconosModernos.Text = "Iconos modernos";
            chkIconosModernos.UseVisualStyleBackColor = true;
            // 
            // grpRegistro
            // 
            grpRegistro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpRegistro.Controls.Add(chkLogsEnTiempoReal);
            grpRegistro.Controls.Add(chkAutoScroll);
            
            grpRegistro.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpRegistro.ForeColor = Color.FromArgb(32, 64, 94);
            grpRegistro.Location = new Point(24, 378);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(592, 101);
            grpRegistro.TabIndex = 3;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de actividad";
            // 
            // chkLogsEnTiempoReal
            // 
            chkLogsEnTiempoReal.AutoSize = true;
            chkLogsEnTiempoReal.Font = new Font("Segoe UI", 9F);
            chkLogsEnTiempoReal.Location = new Point(18, 35);
            chkLogsEnTiempoReal.Name = "chkLogsEnTiempoReal";
            chkLogsEnTiempoReal.TabIndex = 0;
            chkLogsEnTiempoReal.Text = "Logs en tiempo real";
            chkLogsEnTiempoReal.UseVisualStyleBackColor = true;
            // 
            // chkAutoScroll
            // 
            chkAutoScroll.AutoSize = true;
            chkAutoScroll.Font = new Font("Segoe UI", 9F);
            chkAutoScroll.Location = new Point(254, 35);
            chkAutoScroll.Name = "chkAutoScroll";
            chkAutoScroll.TabIndex = 1;
            chkAutoScroll.Text = "Auto-scroll en logs";
            chkAutoScroll.UseVisualStyleBackColor = true;
            // 
            // chkConfirmarDestructivos
            // 
            chkConfirmarDestructivos.AutoSize = true;
            chkConfirmarDestructivos.Font = new Font("Segoe UI", 9F);
            chkConfirmarDestructivos.Location = new Point(18, 33);
            chkConfirmarDestructivos.Name = "chkConfirmarDestructivos";
            chkConfirmarDestructivos.TabIndex = 0;
            chkConfirmarDestructivos.Text = "Confirmar acciones destructivas";
            chkConfirmarDestructivos.UseVisualStyleBackColor = true;
            // 
            // grpSeguridad
            // 
            grpSeguridad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSeguridad.Controls.Add(chkConfirmarDestructivos);
            grpSeguridad.Controls.Add(lblNotaSeguridad);
            grpSeguridad.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpSeguridad.ForeColor = Color.FromArgb(32, 64, 94);
            grpSeguridad.Location = new Point(24, 493);
            grpSeguridad.Name = "grpSeguridad";
            grpSeguridad.Size = new Size(592, 103);
            grpSeguridad.TabIndex = 4;
            grpSeguridad.TabStop = false;
            grpSeguridad.Text = "Seguridad";
            // 
            // lblNotaSeguridad
            // 
            lblNotaSeguridad.AutoSize = true;
            lblNotaSeguridad.Font = new Font("Segoe UI", 8.5F);
            lblNotaSeguridad.ForeColor = Color.FromArgb(94, 105, 120);
            lblNotaSeguridad.Location = new Point(39, 65);
            lblNotaSeguridad.Name = "lblNotaSeguridad";
            lblNotaSeguridad.Size = new Size(483, 20);
            lblNotaSeguridad.TabIndex = 1;
            lblNotaSeguridad.Text = "Solicitar confirmación antes de eliminar archivos o descartar cambios.";
            // 
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(237, 241, 246);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Controls.Add(btnGuardar);
            panelFooter.Controls.Add(btnCancelar);
            panelFooter.Location = new Point(0, 623);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(640, 69);
            panelFooter.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(48, 116, 189);
            btnGuardar.DialogResult = DialogResult.OK;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(392, 16);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(106, 38);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(508, 16);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 38);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FrmConfiguracion
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 248, 251);
            CancelButton = btnCancelar;
            ClientSize = new Size(640, 692);
            Controls.Add(lblIntro);
            Controls.Add(grpRepositorio);
            Controls.Add(grpApariencia);
            Controls.Add(grpRegistro);
            Controls.Add(grpSeguridad);
            Controls.Add(panelFooter);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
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
            grpSeguridad.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
