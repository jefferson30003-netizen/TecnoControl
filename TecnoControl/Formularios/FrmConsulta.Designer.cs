namespace TecnoControl.Formularios
{
    partial class FrmConsulta
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            btnBuscar = new Button();
            btnTodos = new Button();
            dgvResultado = new DataGridView();
            lblTotal = new Label();
            pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(31, 59, 87);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(820, 55);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(18, 11);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Consulta de Productos";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(20, 78);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(88, 75);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(210, 25);
            txtNombre.TabIndex = 0;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 10F);
            lblCategoria.Location = new Point(315, 78);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Text = "Categoría:";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Font = new Font("Segoe UI", 10F);
            cboCategoria.Location = new Point(392, 74);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(160, 25);
            cboCategoria.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(46, 117, 182);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(568, 72);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 30);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Font = new Font("Segoe UI", 10F);
            btnTodos.Location = new Point(678, 72);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(122, 30);
            btnTodos.TabIndex = 3;
            btnTodos.Text = "Mostrar todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvResultado
            // 
            dgvResultado.AllowUserToAddRows = false;
            dgvResultado.AllowUserToDeleteRows = false;
            dgvResultado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResultado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultado.BackgroundColor = Color.White;
            dgvResultado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultado.Location = new Point(20, 115);
            dgvResultado.Name = "dgvResultado";
            dgvResultado.ReadOnly = true;
            dgvResultado.RowHeadersVisible = false;
            dgvResultado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultado.Size = new Size(780, 300);
            dgvResultado.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 425);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Registros encontrados: 0";
            // 
            // FrmConsulta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(820, 460);
            Controls.Add(lblTotal);
            Controls.Add(dgvResultado);
            Controls.Add(btnTodos);
            Controls.Add(btnBuscar);
            Controls.Add(cboCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(pnlEncabezado);
            Name = "FrmConsulta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Tienda - Consulta";
            Load += FrmConsulta_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCategoria;
        private ComboBox cboCategoria;
        private Button btnBuscar;
        private Button btnTodos;
        private DataGridView dgvResultado;
        private Label lblTotal;
    }
}
