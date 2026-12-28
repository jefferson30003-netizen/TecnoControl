namespace TecnoControl.Formularios
{
    partial class FrmClientes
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
            grpDatos = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCedula = new Label();
            txtCedula = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvClientes = new DataGridView();
            lblTotal = new Label();
            pnlEncabezado.SuspendLayout();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            //
            // pnlEncabezado
            //
            pnlEncabezado.BackColor = Color.FromArgb(31, 59, 87);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1000, 55);
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(18, 11);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Gestión de Clientes";
            //
            // grpDatos
            //
            grpDatos.Controls.Add(lblCodigo);
            grpDatos.Controls.Add(txtCodigo);
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(lblCedula);
            grpDatos.Controls.Add(txtCedula);
            grpDatos.Controls.Add(lblTelefono);
            grpDatos.Controls.Add(txtTelefono);
            grpDatos.Controls.Add(lblCorreo);
            grpDatos.Controls.Add(txtCorreo);
            grpDatos.Controls.Add(lblDireccion);
            grpDatos.Controls.Add(txtDireccion);
            grpDatos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDatos.Location = new Point(20, 70);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(330, 275);
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del cliente";
            //
            // lblCodigo
            //
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 10F);
            lblCodigo.Location = new Point(15, 35);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Text = "Código:";
            //
            // txtCodigo
            //
            txtCodigo.Font = new Font("Segoe UI", 10F);
            txtCodigo.Location = new Point(100, 32);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(80, 25);
            txtCodigo.TabIndex = 0;
            txtCodigo.ReadOnly = true;
            txtCodigo.BackColor = Color.Gainsboro;
            txtCodigo.TabStop = false;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(15, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(100, 72);
            txtNombre.Name = "txtNombre";
            txtNombre.MaxLength = 100;
            txtNombre.Size = new Size(215, 25);
            txtNombre.TabIndex = 1;
            //
            // lblCedula
            //
            lblCedula.AutoSize = true;
            lblCedula.Font = new Font("Segoe UI", 10F);
            lblCedula.Location = new Point(15, 115);
            lblCedula.Name = "lblCedula";
            lblCedula.Text = "Cédula:";
            //
            // txtCedula
            //
            txtCedula.Font = new Font("Segoe UI", 10F);
            txtCedula.Location = new Point(100, 112);
            txtCedula.Name = "txtCedula";
            txtCedula.MaxLength = 13;
            txtCedula.Size = new Size(215, 25);
            txtCedula.TabIndex = 2;
            //
            // lblTelefono
            //
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10F);
            lblTelefono.Location = new Point(15, 155);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";
            //
            // txtTelefono
            //
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(100, 152);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.MaxLength = 12;
            txtTelefono.Size = new Size(215, 25);
            txtTelefono.TabIndex = 3;
            //
            // lblCorreo
            //
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(15, 195);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo:";
            //
            // txtCorreo
            //
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.Location = new Point(100, 192);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.MaxLength = 100;
            txtCorreo.Size = new Size(215, 25);
            txtCorreo.TabIndex = 4;
            //
            // lblDireccion
            //
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 10F);
            lblDireccion.Location = new Point(15, 235);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Text = "Dirección:";
            //
            // txtDireccion
            //
            txtDireccion.Font = new Font("Segoe UI", 10F);
            txtDireccion.Location = new Point(100, 232);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.MaxLength = 150;
            txtDireccion.Size = new Size(215, 25);
            txtDireccion.TabIndex = 5;
            //
            // btnNuevo
            //
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Font = new Font("Segoe UI", 10F);
            btnNuevo.Location = new Point(20, 355);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(160, 40);
            btnNuevo.Text = "Nuevo / Limpiar";
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.FromArgb(56, 142, 60);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.Location = new Point(190, 355);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnActualizar
            //
            btnActualizar.BackColor = Color.FromArgb(46, 117, 182);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.Location = new Point(20, 405);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(160, 40);
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_Click;
            //
            // btnEliminar
            //
            btnEliminar.BackColor = Color.FromArgb(198, 40, 40);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.Location = new Point(190, 405);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(160, 40);
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            //
            // lblBuscar
            //
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.Location = new Point(370, 78);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar:";
            //
            // txtBuscar
            //
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(430, 75);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Nombre o cédula";
            txtBuscar.Size = new Size(250, 25);
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // dgvClientes
            //
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(370, 110);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(610, 335);
            dgvClientes.CellClick += dgvClientes_CellClick;
            //
            // lblTotal
            //
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(370, 455);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total de clientes: 0";
            //
            // FrmClientes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1000, 490);
            Controls.Add(lblTotal);
            Controls.Add(dgvClientes);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(grpDatos);
            Controls.Add(pnlEncabezado);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TecnoControl - Clientes";
            Load += FrmClientes_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private GroupBox grpDatos;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCedula;
        private TextBox txtCedula;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private DataGridView dgvClientes;
        private Label lblTotal;
    }
}
