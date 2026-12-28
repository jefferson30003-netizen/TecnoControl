namespace TecnoControl.Formularios
{
    partial class FrmReportes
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
            tabReportes = new TabControl();
            tabVentas = new TabPage();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnBuscarVentas = new Button();
            dgvVentas = new DataGridView();
            lblResumenVentas = new Label();
            lblDetalle = new Label();
            dgvDetalleVenta = new DataGridView();
            tabStock = new TabPage();
            lblLimite = new Label();
            nudLimite = new NumericUpDown();
            btnBuscarStock = new Button();
            dgvStock = new DataGridView();
            lblResumenStock = new Label();
            pnlEncabezado.SuspendLayout();
            tabReportes.SuspendLayout();
            tabVentas.SuspendLayout();
            tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLimite).BeginInit();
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
            lblTitulo.Text = "Reportes";
            //
            // tabReportes
            //
            tabReportes.Controls.Add(tabVentas);
            tabReportes.Controls.Add(tabStock);
            tabReportes.Font = new Font("Segoe UI", 10F);
            tabReportes.Location = new Point(15, 65);
            tabReportes.Name = "tabReportes";
            tabReportes.SelectedIndex = 0;
            tabReportes.Size = new Size(970, 480);
            //
            // tabVentas
            //
            tabVentas.BackColor = Color.FromArgb(245, 248, 252);
            tabVentas.Controls.Add(lblDesde);
            tabVentas.Controls.Add(dtpDesde);
            tabVentas.Controls.Add(lblHasta);
            tabVentas.Controls.Add(dtpHasta);
            tabVentas.Controls.Add(btnBuscarVentas);
            tabVentas.Controls.Add(dgvVentas);
            tabVentas.Controls.Add(lblResumenVentas);
            tabVentas.Controls.Add(lblDetalle);
            tabVentas.Controls.Add(dgvDetalleVenta);
            tabVentas.Name = "tabVentas";
            tabVentas.Text = "Ventas por fecha";
            //
            // lblDesde
            //
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(15, 20);
            lblDesde.Name = "lblDesde";
            lblDesde.Text = "Desde:";
            //
            // dtpDesde
            //
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(70, 16);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(130, 25);
            //
            // lblHasta
            //
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(220, 20);
            lblHasta.Name = "lblHasta";
            lblHasta.Text = "Hasta:";
            //
            // dtpHasta
            //
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(272, 16);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(130, 25);
            //
            // btnBuscarVentas
            //
            btnBuscarVentas.BackColor = Color.FromArgb(46, 117, 182);
            btnBuscarVentas.FlatStyle = FlatStyle.Flat;
            btnBuscarVentas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscarVentas.ForeColor = Color.White;
            btnBuscarVentas.Location = new Point(425, 13);
            btnBuscarVentas.Name = "btnBuscarVentas";
            btnBuscarVentas.Size = new Size(120, 32);
            btnBuscarVentas.Text = "Buscar";
            btnBuscarVentas.UseVisualStyleBackColor = false;
            btnBuscarVentas.Click += btnBuscarVentas_Click;
            //
            // dgvVentas
            //
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.Location = new Point(15, 58);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(560, 340);
            dgvVentas.CellClick += dgvVentas_CellClick;
            //
            // lblResumenVentas
            //
            lblResumenVentas.AutoSize = true;
            lblResumenVentas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumenVentas.ForeColor = Color.FromArgb(31, 59, 87);
            lblResumenVentas.Location = new Point(15, 408);
            lblResumenVentas.Name = "lblResumenVentas";
            lblResumenVentas.Text = "Ventas encontradas: 0";
            //
            // lblDetalle
            //
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetalle.Location = new Point(590, 35);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Text = "Seleccione una venta para ver su detalle";
            //
            // dgvDetalleVenta
            //
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AllowUserToDeleteRows = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVenta.BackgroundColor = Color.White;
            dgvDetalleVenta.Location = new Point(590, 58);
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.RowHeadersVisible = false;
            dgvDetalleVenta.Size = new Size(355, 340);
            //
            // tabStock
            //
            tabStock.BackColor = Color.FromArgb(245, 248, 252);
            tabStock.Controls.Add(lblLimite);
            tabStock.Controls.Add(nudLimite);
            tabStock.Controls.Add(btnBuscarStock);
            tabStock.Controls.Add(dgvStock);
            tabStock.Controls.Add(lblResumenStock);
            tabStock.Name = "tabStock";
            tabStock.Text = "Existencias bajas";
            //
            // lblLimite
            //
            lblLimite.AutoSize = true;
            lblLimite.Location = new Point(15, 20);
            lblLimite.Name = "lblLimite";
            lblLimite.Text = "Mostrar productos con stock igual o menor a:";
            //
            // nudLimite
            //
            nudLimite.Location = new Point(305, 16);
            nudLimite.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudLimite.Name = "nudLimite";
            nudLimite.Size = new Size(80, 25);
            nudLimite.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnBuscarStock
            //
            btnBuscarStock.BackColor = Color.FromArgb(46, 117, 182);
            btnBuscarStock.FlatStyle = FlatStyle.Flat;
            btnBuscarStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscarStock.ForeColor = Color.White;
            btnBuscarStock.Location = new Point(405, 13);
            btnBuscarStock.Name = "btnBuscarStock";
            btnBuscarStock.Size = new Size(120, 32);
            btnBuscarStock.Text = "Buscar";
            btnBuscarStock.UseVisualStyleBackColor = false;
            btnBuscarStock.Click += btnBuscarStock_Click;
            //
            // dgvStock
            //
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.BackgroundColor = Color.White;
            dgvStock.Location = new Point(15, 58);
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersVisible = false;
            dgvStock.Size = new Size(930, 340);
            //
            // lblResumenStock
            //
            lblResumenStock.AutoSize = true;
            lblResumenStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumenStock.ForeColor = Color.FromArgb(198, 40, 40);
            lblResumenStock.Location = new Point(15, 408);
            lblResumenStock.Name = "lblResumenStock";
            lblResumenStock.Text = "";
            //
            // FrmReportes
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1000, 560);
            Controls.Add(tabReportes);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TecnoControl - Reportes";
            Load += FrmReportes_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            tabVentas.ResumeLayout(false);
            tabVentas.PerformLayout();
            tabStock.ResumeLayout(false);
            tabStock.PerformLayout();
            tabReportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLimite).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private TabControl tabReportes;
        private TabPage tabVentas;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnBuscarVentas;
        private DataGridView dgvVentas;
        private Label lblResumenVentas;
        private Label lblDetalle;
        private DataGridView dgvDetalleVenta;
        private TabPage tabStock;
        private Label lblLimite;
        private NumericUpDown nudLimite;
        private Button btnBuscarStock;
        private DataGridView dgvStock;
        private Label lblResumenStock;
    }
}
