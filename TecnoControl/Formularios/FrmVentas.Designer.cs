namespace TecnoControl.Formularios
{
    partial class FrmVentas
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
            grpVenta = new GroupBox();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblFecha = new Label();
            lblVendedor = new Label();
            grpProducto = new GroupBox();
            lblProducto = new Label();
            cboProducto = new ComboBox();
            lblPrecio = new Label();
            lblDisponible = new Label();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            dgvDetalle = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colProducto = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            btnQuitar = new Button();
            btnNueva = new Button();
            btnRegistrar = new Button();
            pnlEncabezado.SuspendLayout();
            grpVenta.SuspendLayout();
            grpProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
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
            lblTitulo.Text = "Registro de Ventas";
            //
            // grpVenta
            //
            grpVenta.Controls.Add(lblCliente);
            grpVenta.Controls.Add(cboCliente);
            grpVenta.Controls.Add(lblFecha);
            grpVenta.Controls.Add(lblVendedor);
            grpVenta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpVenta.Location = new Point(20, 70);
            grpVenta.Name = "grpVenta";
            grpVenta.Size = new Size(460, 125);
            grpVenta.TabStop = false;
            grpVenta.Text = "Datos de la venta";
            //
            // lblCliente
            //
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 10F);
            lblCliente.Location = new Point(15, 35);
            lblCliente.Name = "lblCliente";
            lblCliente.Text = "Cliente:";
            //
            // cboCliente
            //
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 10F);
            cboCliente.Location = new Point(95, 32);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(345, 25);
            cboCliente.TabIndex = 0;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10F);
            lblFecha.Location = new Point(15, 75);
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Fecha:";
            //
            // lblVendedor
            //
            lblVendedor.AutoSize = true;
            lblVendedor.Font = new Font("Segoe UI", 10F);
            lblVendedor.Location = new Point(190, 75);
            lblVendedor.Name = "lblVendedor";
            lblVendedor.Text = "Vendedor:";
            //
            // grpProducto
            //
            grpProducto.Controls.Add(lblProducto);
            grpProducto.Controls.Add(cboProducto);
            grpProducto.Controls.Add(lblPrecio);
            grpProducto.Controls.Add(lblDisponible);
            grpProducto.Controls.Add(lblCantidad);
            grpProducto.Controls.Add(nudCantidad);
            grpProducto.Controls.Add(btnAgregar);
            grpProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpProducto.Location = new Point(20, 210);
            grpProducto.Name = "grpProducto";
            grpProducto.Size = new Size(460, 200);
            grpProducto.TabStop = false;
            grpProducto.Text = "Agregar producto";
            //
            // lblProducto
            //
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 10F);
            lblProducto.Location = new Point(15, 35);
            lblProducto.Name = "lblProducto";
            lblProducto.Text = "Producto:";
            //
            // cboProducto
            //
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Font = new Font("Segoe UI", 10F);
            cboProducto.Location = new Point(95, 32);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(345, 25);
            cboProducto.TabIndex = 1;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            //
            // lblPrecio
            //
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 10F);
            lblPrecio.Location = new Point(95, 70);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Text = "Precio: -";
            //
            // lblDisponible
            //
            lblDisponible.AutoSize = true;
            lblDisponible.Font = new Font("Segoe UI", 10F);
            lblDisponible.Location = new Point(280, 70);
            lblDisponible.Name = "lblDisponible";
            lblDisponible.Text = "Disponible: -";
            //
            // lblCantidad
            //
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 10F);
            lblCantidad.Location = new Point(15, 110);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Text = "Cantidad:";
            //
            // nudCantidad
            //
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(95, 107);
            nudCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(90, 25);
            nudCantidad.TabIndex = 2;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(46, 117, 182);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(95, 145);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(345, 38);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar a la venta";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // dgvDetalle
            //
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colProducto, colPrecio, colCantidad, colSubtotal });
            dgvDetalle.Location = new Point(500, 78);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(480, 332);
            dgvDetalle.TabIndex = 4;
            //
            // columnas
            //
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";
            colCodigo.FillWeight = 45F;
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.FillWeight = 150F;
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            colPrecio.FillWeight = 70F;
            colCantidad.HeaderText = "Cant.";
            colCantidad.Name = "colCantidad";
            colCantidad.FillWeight = 45F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.FillWeight = 80F;
            //
            // lblTotal
            //
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(31, 59, 87);
            lblTotal.Location = new Point(640, 420);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(340, 35);
            lblTotal.Text = "Total: RD$ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnQuitar
            //
            btnQuitar.BackColor = Color.FromArgb(198, 40, 40);
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuitar.ForeColor = Color.White;
            btnQuitar.Location = new Point(500, 422);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(130, 34);
            btnQuitar.TabIndex = 5;
            btnQuitar.Text = "Quitar producto";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            //
            // btnNueva
            //
            btnNueva.BackColor = Color.White;
            btnNueva.FlatStyle = FlatStyle.Flat;
            btnNueva.Font = new Font("Segoe UI", 10F);
            btnNueva.Location = new Point(20, 470);
            btnNueva.Name = "btnNueva";
            btnNueva.Size = new Size(200, 42);
            btnNueva.TabIndex = 7;
            btnNueva.Text = "Nueva venta / Limpiar";
            btnNueva.UseVisualStyleBackColor = false;
            btnNueva.Click += btnNueva_Click;
            //
            // btnRegistrar
            //
            btnRegistrar.BackColor = Color.FromArgb(56, 142, 60);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(740, 466);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(240, 48);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar venta";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            //
            // FrmVentas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1000, 530);
            Controls.Add(btnRegistrar);
            Controls.Add(btnNueva);
            Controls.Add(btnQuitar);
            Controls.Add(lblTotal);
            Controls.Add(dgvDetalle);
            Controls.Add(grpProducto);
            Controls.Add(grpVenta);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmVentas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TecnoControl - Ventas";
            Load += FrmVentas_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpVenta.ResumeLayout(false);
            grpVenta.PerformLayout();
            grpProducto.ResumeLayout(false);
            grpProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private GroupBox grpVenta;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblFecha;
        private Label lblVendedor;
        private GroupBox grpProducto;
        private Label lblProducto;
        private ComboBox cboProducto;
        private Label lblPrecio;
        private Label lblDisponible;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colSubtotal;
        private Label lblTotal;
        private Button btnQuitar;
        private Button btnNueva;
        private Button btnRegistrar;
    }
}
