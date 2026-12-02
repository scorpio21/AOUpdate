using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate
{
    partial class FrmPrimerCommitProyecto
    {
        private TableLayoutPanel tabla;
        private FlowLayoutPanel botones;
        private ListView lista;
        private ColumnHeader colRuta, colBytes, colAviso;
        private TextBox txtMensaje;
        private Label lblMensaje, lblEstado;
        private Button btnCargar, btnTodos, btnNinguno, btnCommit, btnCerrar;
        private void InitializeComponent()
        {
            tabla = new TableLayoutPanel(); botones = new FlowLayoutPanel(); lista = new ListView();
            colRuta = new ColumnHeader(); colBytes = new ColumnHeader(); colAviso = new ColumnHeader();
            txtMensaje = new TextBox(); lblMensaje = new Label(); lblEstado = new Label();
            btnCargar = new Button(); btnTodos = new Button(); btnNinguno = new Button(); btnCommit = new Button(); btnCerrar = new Button();
            tabla.SuspendLayout(); botones.SuspendLayout(); SuspendLayout();
            tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.Padding = new Padding(12); tabla.ColumnCount = 1; tabla.RowCount = 5;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F)); tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            lista.Name = "lista"; lista.Dock = DockStyle.Fill; lista.View = View.Details; lista.FullRowSelect = true; lista.CheckBoxes = true;
            colRuta.Text = "Archivo"; colRuta.Width = 360; colBytes.Text = "Bytes"; colBytes.Width = 90; colAviso.Text = "Aviso"; colAviso.Width = 320;
            lista.Columns.AddRange(new ColumnHeader[] { colRuta, colBytes, colAviso }); lista.ItemCheck += lista_ItemCheck;
            lblMensaje.Name = "lblMensaje"; lblMensaje.Text = "Mensaje del primer commit:"; lblMensaje.Dock = DockStyle.Fill;
            txtMensaje.Name = "txtMensaje"; txtMensaje.Text = "Initial commit"; txtMensaje.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblEstado.Name = "lblEstado"; lblEstado.Text = "Pulsa Cargar archivos. Los archivos ignorados por Git no se muestran."; lblEstado.Dock = DockStyle.Fill;
            botones.Name = "botones"; botones.Dock = DockStyle.Fill; botones.WrapContents = false;
            btnCargar.Name = "btnCargar"; btnCargar.Text = "Cargar archivos"; btnCargar.Size = new Size(130,34); btnCargar.Click += btnCargar_Click;
            btnTodos.Name = "btnTodos"; btnTodos.Text = "Seleccionar todos"; btnTodos.Size = new Size(140,34); btnTodos.Click += btnTodos_Click;
            btnNinguno.Name = "btnNinguno"; btnNinguno.Text = "Deseleccionar"; btnNinguno.Size = new Size(120,34); btnNinguno.Click += btnNinguno_Click;
            btnCommit.Name = "btnCommit"; btnCommit.Text = "Crear commit local"; btnCommit.Size = new Size(145,34); btnCommit.Click += btnCommit_Click;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(90,34); btnCerrar.DialogResult = DialogResult.Cancel;
            botones.Controls.Add(btnCargar); botones.Controls.Add(btnTodos); botones.Controls.Add(btnNinguno); botones.Controls.Add(btnCommit); botones.Controls.Add(btnCerrar);
            tabla.Controls.Add(lista,0,0); tabla.Controls.Add(lblMensaje,0,1); tabla.Controls.Add(txtMensaje,0,2); tabla.Controls.Add(lblEstado,0,3); tabla.Controls.Add(botones,0,4);
            Controls.Add(tabla); Name = "FrmPrimerCommitProyecto"; Text = "Preparar primer commit local"; ClientSize = new Size(850,570); MinimumSize = new Size(760,450);
            AutoScaleDimensions = new SizeF(7F,15F); AutoScaleMode = AutoScaleMode.Font; StartPosition = FormStartPosition.CenterParent; CancelButton = btnCerrar;
            tabla.ResumeLayout(false); tabla.PerformLayout(); botones.ResumeLayout(false); ResumeLayout(false);
        }
    }
}
