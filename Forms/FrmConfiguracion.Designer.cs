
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
            SuspendLayout();
            // 
            // lblRuta
            // 
            lblRuta.AutoSize = true;
            lblRuta.Location = new Point(13, 15);
            lblRuta.Name = "lblRuta";
            lblRuta.Size = new Size(173, 25);
            lblRuta.TabIndex = 0;
            lblRuta.Text = "Ruta del repositorio:";
            // 
            // txtRutaRepo
            // 
            txtRutaRepo.Location = new Point(13, 45);
            txtRutaRepo.Margin = new Padding(3, 4, 3, 4);
            txtRutaRepo.Name = "txtRutaRepo";
            txtRutaRepo.Size = new Size(480, 31);
            txtRutaRepo.TabIndex = 1;
            // 
            // btnExaminar
            // 
            btnExaminar.Location = new Point(500, 44);
            btnExaminar.Margin = new Padding(3, 4, 3, 4);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(42, 35);
            btnExaminar.TabIndex = 2;
            btnExaminar.Text = "...";
            btnExaminar.UseVisualStyleBackColor = true;
            btnExaminar.Click += BtnExaminar_Click;
            // 
            // lblRama
            // 
            lblRama.AutoSize = true;
            lblRama.Location = new Point(13, 95);
            lblRama.Name = "lblRama";
            lblRama.Size = new Size(159, 25);
            lblRama.TabIndex = 3;
            lblRama.Text = "Rama por defecto:";
            // 
            // cmbRamaPorDefecto
            // 
            cmbRamaPorDefecto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRamaPorDefecto.FormattingEnabled = true;
            cmbRamaPorDefecto.Items.AddRange(new object[] { "main", "aolibre" });
            cmbRamaPorDefecto.Location = new Point(13, 125);
            cmbRamaPorDefecto.Margin = new Padding(3, 4, 3, 4);
            cmbRamaPorDefecto.Name = "cmbRamaPorDefecto";
            cmbRamaPorDefecto.Size = new Size(222, 33);
            cmbRamaPorDefecto.TabIndex = 4;
            // 
            // chkModoOscuro
            // 
            chkModoOscuro.AutoSize = true;
            chkModoOscuro.Location = new Point(13, 185);
            chkModoOscuro.Margin = new Padding(3, 4, 3, 4);
            chkModoOscuro.Name = "chkModoOscuro";
            chkModoOscuro.Size = new Size(146, 29);
            chkModoOscuro.TabIndex = 5;
            chkModoOscuro.Text = "Modo oscuro";
            chkModoOscuro.UseVisualStyleBackColor = true;
            // 
            // chkIconosModernos
            // 
            chkIconosModernos.AutoSize = true;
            chkIconosModernos.Location = new Point(13, 222);
            chkIconosModernos.Margin = new Padding(3, 4, 3, 4);
            chkIconosModernos.Name = "chkIconosModernos";
            chkIconosModernos.Size = new Size(178, 29);
            chkIconosModernos.TabIndex = 6;
            chkIconosModernos.Text = "Iconos modernos";
            chkIconosModernos.UseVisualStyleBackColor = true;
            // 
            // chkLogsEnTiempoReal
            // 
            chkLogsEnTiempoReal.AutoSize = true;
            chkLogsEnTiempoReal.Location = new Point(13, 260);
            chkLogsEnTiempoReal.Margin = new Padding(3, 4, 3, 4);
            chkLogsEnTiempoReal.Name = "chkLogsEnTiempoReal";
            chkLogsEnTiempoReal.Size = new Size(195, 29);
            chkLogsEnTiempoReal.TabIndex = 7;
            chkLogsEnTiempoReal.Text = "Logs en tiempo real";
            chkLogsEnTiempoReal.UseVisualStyleBackColor = true;
            // 
            // chkAutoScroll
            // 
            chkAutoScroll.AutoSize = true;
            chkAutoScroll.Location = new Point(13, 298);
            chkAutoScroll.Margin = new Padding(3, 4, 3, 4);
            chkAutoScroll.Name = "chkAutoScroll";
            chkAutoScroll.Size = new Size(188, 29);
            chkAutoScroll.TabIndex = 8;
            chkAutoScroll.Text = "Auto-scroll en logs";
            chkAutoScroll.UseVisualStyleBackColor = true;
            // 
            // chkConfirmarDestructivos
            // 
            chkConfirmarDestructivos.AutoSize = true;
            chkConfirmarDestructivos.Location = new Point(13, 335);
            chkConfirmarDestructivos.Margin = new Padding(3, 4, 3, 4);
            chkConfirmarDestructivos.Name = "chkConfirmarDestructivos";
            chkConfirmarDestructivos.Size = new Size(288, 29);
            chkConfirmarDestructivos.TabIndex = 9;
            chkConfirmarDestructivos.Text = "Confirmar acciones destructivas";
            chkConfirmarDestructivos.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.DialogResult = DialogResult.OK;
            btnGuardar.Location = new Point(347, 420);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(96, 40);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(447, 420);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(96, 40);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FrmConfiguracion
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(556, 480);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(chkConfirmarDestructivos);
            Controls.Add(chkAutoScroll);
            Controls.Add(chkLogsEnTiempoReal);
            Controls.Add(chkIconosModernos);
            Controls.Add(chkModoOscuro);
            Controls.Add(cmbRamaPorDefecto);
            Controls.Add(lblRama);
            Controls.Add(btnExaminar);
            Controls.Add(txtRutaRepo);
            Controls.Add(lblRuta);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConfiguracion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración avanzada";
            ResumeLayout(false);
            PerformLayout();

        }
    }
 }
