using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmIssueGestion
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tabla;
        private FlowLayoutPanel panelEstado;
        private FlowLayoutPanel botones;
        private Label lblEtiquetas, lblAsignados, lblEstadoActual, estado;
        private TextBox txtEtiquetas, txtAsignados;
        private Button btnEtiquetas, btnAsignados, btnEstado, cerrar, btnEditarContenido;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabla = new TableLayoutPanel();
            lblEtiquetas = new Label();
            txtEtiquetas = new TextBox();
            lblAsignados = new Label();
            txtAsignados = new TextBox();
            panelEstado = new FlowLayoutPanel();
            lblEstadoActual = new Label();
            estado = new Label();
            botones = new FlowLayoutPanel();
            cerrar = new Button();
            btnEstado = new Button();
            btnAsignados = new Button();
            btnEtiquetas = new Button();
            btnEditarContenido = new Button();
            tabla.SuspendLayout();
            panelEstado.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            // 
            // tabla
            // 
            tabla.ColumnCount = 1;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.Controls.Add(btnEditarContenido, 0, 0);
            tabla.Controls.Add(lblEtiquetas, 0, 1);
            tabla.Controls.Add(txtEtiquetas, 0, 2);
            tabla.Controls.Add(lblAsignados, 0, 3);
            tabla.Controls.Add(txtAsignados, 0, 4);
            tabla.Controls.Add(panelEstado, 0, 5);
            tabla.Controls.Add(estado, 0, 6);
            tabla.Controls.Add(botones, 0, 7);
            tabla.Dock = DockStyle.Fill;
            tabla.Location = new Point(0, 0);
            tabla.Name = "tabla";
            tabla.Padding = new Padding(12);
            tabla.RowCount = 8;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tabla.Size = new Size(744, 358);
            tabla.TabIndex = 0;
            // 
            // lblEtiquetas
            // 
            lblEtiquetas.Dock = DockStyle.Fill;
            lblEtiquetas.Location = new Point(15, 55);
            lblEtiquetas.Name = "lblEtiquetas";
            lblEtiquetas.Size = new Size(714, 22);
            lblEtiquetas.TabIndex = 0;
            lblEtiquetas.Text = "Etiquetas (separadas por comas):";
            // 
            // txtEtiquetas
            // 
            txtEtiquetas.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEtiquetas.Location = new Point(15, 84);
            txtEtiquetas.Name = "txtEtiquetas";
            txtEtiquetas.Size = new Size(714, 23);
            txtEtiquetas.TabIndex = 1;
            // 
            // lblAsignados
            // 
            lblAsignados.Dock = DockStyle.Fill;
            lblAsignados.Location = new Point(15, 115);
            lblAsignados.Name = "lblAsignados";
            lblAsignados.Size = new Size(714, 22);
            lblAsignados.TabIndex = 2;
            lblAsignados.Text = "Usuarios asignados (logins separados por comas):";
            // 
            // txtAsignados
            // 
            txtAsignados.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAsignados.Location = new Point(15, 144);
            txtAsignados.Name = "txtAsignados";
            txtAsignados.Size = new Size(714, 23);
            txtAsignados.TabIndex = 3;
            // 
            // panelEstado
            // 
            panelEstado.Controls.Add(lblEstadoActual);
            btnEditarContenido.Name = "btnEditarContenido";
            btnEditarContenido.Text = "Editar contenido…";
            btnEditarContenido.Location = new Point(15, 15);
            btnEditarContenido.Size = new Size(220, 34);
            btnEditarContenido.Anchor = AnchorStyles.Left;
            btnEditarContenido.TabIndex = 0;
            btnEditarContenido.FlatStyle = FlatStyle.Flat;
            panelEstado.Dock = DockStyle.Fill;
            panelEstado.Location = new Point(15, 175);
            panelEstado.Name = "panelEstado";
            panelEstado.Size = new Size(714, 26);
            panelEstado.TabIndex = 4;
            // 
            // lblEstadoActual
            // 
            lblEstadoActual.AutoSize = true;
            lblEstadoActual.Location = new Point(3, 0);
            lblEstadoActual.Text = "Estado: —";
            lblEstadoActual.Name = "lblEstadoActual";
            lblEstadoActual.Size = new Size(56, 15);
            lblEstadoActual.TabIndex = 0;
            // 
            // estado
            // 
            estado.AutoEllipsis = true;
            estado.Dock = DockStyle.Fill;
            estado.Location = new Point(15, 207);
            estado.Name = "estado";
            estado.Size = new Size(714, 94);
            estado.TabIndex = 5;
            estado.Text = "Separa los nombres por comas. Vacío significa quitar todos.";
            // 
            // botones
            // 
            botones.Controls.Add(cerrar);
            botones.Controls.Add(btnEstado);
            botones.Controls.Add(btnAsignados);
            botones.Controls.Add(btnEtiquetas);
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.Location = new Point(15, 307);
            botones.Name = "botones";
            botones.Size = new Size(714, 36);
            botones.TabIndex = 6;
            // 
            // cerrar
            // 
            cerrar.Location = new Point(597, 3);
            cerrar.Name = "cerrar";
            cerrar.Size = new Size(90, 23);
            cerrar.TabIndex = 0;
            cerrar.Text = "Cerrar";
            cerrar.Click += cerrar_Click;
            // 
            // btnEstado
            // 
            btnEstado.Location = new Point(446, 3);
            btnEstado.Name = "btnEstado";
            btnEstado.Size = new Size(145, 23);
            btnEstado.TabIndex = 1;
            // 
            // btnAsignados
            // 
            btnAsignados.Location = new Point(285, 3);
            btnAsignados.Name = "btnAsignados";
            btnAsignados.Size = new Size(155, 23);
            btnAsignados.TabIndex = 2;
            btnAsignados.Text = "Guardar asignados";
            // 
            // btnEtiquetas
            // 
            btnEtiquetas.Location = new Point(124, 3);
            btnEtiquetas.Name = "btnEtiquetas";
            btnEtiquetas.Size = new Size(155, 23);
            btnEtiquetas.TabIndex = 3;
            btnEtiquetas.Text = "Guardar etiquetas";
            // 
            // FrmIssueGestion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 358);
            Controls.Add(tabla);
            MinimumSize = new Size(700, 340);
            Name = "FrmIssueGestion";
            Text = "Gestionar Issue de GitHub";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            panelEstado.ResumeLayout(false);
            panelEstado.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
