namespace TecnoControl.Formularios
{
    partial class FrmPrincipal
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
            menuPrincipal = new MenuStrip();
            mnuArchivo = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            mnuMantenimiento = new ToolStripMenuItem();
            mnuProductos = new ToolStripMenuItem();
            mnuConsultas = new ToolStripMenuItem();
            mnuConsultaProductos = new ToolStripMenuItem();
            mnuAyuda = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnProductos = new Button();
            btnClientes = new Button();
            mnuClientes = new ToolStripMenuItem();
            btnConsulta = new Button();
            btnSalir = new Button();
            btnVentas = new Button();
            btnReportes = new Button();
            mnuReportes = new ToolStripMenuItem();
            mnuVentas = new ToolStripMenuItem();
            mnuRegistrarVenta = new ToolStripMenuItem();
            lblResumen = new Label();
            barraEstado = new StatusStrip();
            lblServidor = new ToolStripStatusLabel();
            lblEspacio = new ToolStripStatusLabel();
            lblFecha = new ToolStripStatusLabel();
            lblUsuario = new ToolStripStatusLabel();
            menuPrincipal.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.Font = new Font("Segoe UI", 10F);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuArchivo, mnuMantenimiento, mnuVentas, mnuConsultas, mnuAyuda });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(760, 27);
            menuPrincipal.TabIndex = 0;
            // 
            // mnuArchivo
            // 
            mnuArchivo.DropDownItems.AddRange(new ToolStripItem[] { mnuCerrarSesion, mnuSalir });
            mnuArchivo.Name = "mnuArchivo";
            mnuArchivo.Text = "Archivo";
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Text = "Cerrar sesión";
            mnuCerrarSesion.Click += CerrarSesion;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Text = "Salir";
            mnuSalir.Click += Salir;
            // 
            // mnuMantenimiento
            // 
            mnuMantenimiento.DropDownItems.AddRange(new ToolStripItem[] { mnuProductos, mnuClientes });
            mnuMantenimiento.Name = "mnuMantenimiento";
            mnuMantenimiento.Text = "Mantenimiento";
            // 
            // mnuProductos
            // 
            mnuProductos.Name = "mnuProductos";
            mnuProductos.Text = "Productos";
            mnuProductos.Click += AbrirProductos;
            // 
            // mnuClientes
            // 
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Text = "Clientes";
            mnuClientes.Click += AbrirClientes;
            // 
            // mnuVentas
            // 
            mnuVentas.DropDownItems.AddRange(new ToolStripItem[] { mnuRegistrarVenta });
            mnuVentas.Name = "mnuVentas";
            mnuVentas.Text = "Ventas";
            // 
            // mnuRegistrarVenta
            // 
            mnuRegistrarVenta.Name = "mnuRegistrarVenta";
            mnuRegistrarVenta.Text = "Registrar venta";
            mnuRegistrarVenta.Click += AbrirVentas;
            // 
            // mnuConsultas
            // 
            mnuConsultas.DropDownItems.AddRange(new ToolStripItem[] { mnuConsultaProductos, mnuReportes });
            mnuConsultas.Name = "mnuConsultas";
            mnuConsultas.Text = "Consultas";
            // 
            // mnuConsultaProductos
            // 
            mnuConsultaProductos.Name = "mnuConsultaProductos";
            mnuConsultaProductos.Text = "Consulta de productos";
            mnuConsultaProductos.Click += AbrirConsulta;
            // 
            // mnuReportes
            // 
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Text = "Reportes";
            mnuReportes.Click += AbrirReportes;
            // 
            // mnuAyuda
            // 
            mnuAyuda.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
            mnuAyuda.Name = "mnuAyuda";
            mnuAyuda.Text = "Ayuda";
            // 
            // mnuAcercaDe
            // 
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Text = "Acerca de";
            mnuAcercaDe.Click += AcercaDe;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(31, 59, 87);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 27);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(760, 95);
            pnlEncabezado.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "TecnoControl";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 11F);
            lblSubtitulo.ForeColor = Color.FromArgb(189, 215, 238);
            lblSubtitulo.Location = new Point(29, 58);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Sistema de gestión para tiendas de computadoras y accesorios";
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(46, 117, 182);
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(30, 145);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(225, 100);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos\r\n(Mantenimiento)";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += AbrirProductos;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(123, 31, 162);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(267, 145);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(225, 100);
            btnClientes.TabIndex = 5;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += AbrirClientes;
            // 
            // btnConsulta
            // 
            btnConsulta.BackColor = Color.FromArgb(56, 142, 60);
            btnConsulta.FlatStyle = FlatStyle.Flat;
            btnConsulta.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnConsulta.ForeColor = Color.White;
            btnConsulta.Location = new Point(30, 257);
            btnConsulta.Name = "btnConsulta";
            btnConsulta.Size = new Size(225, 100);
            btnConsulta.TabIndex = 3;
            btnConsulta.Text = "Consulta de\r\nproductos";
            btnConsulta.UseVisualStyleBackColor = false;
            btnConsulta.Click += AbrirConsulta;
            // 
            // btnVentas
            // 
            btnVentas.BackColor = Color.FromArgb(232, 145, 58);
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(504, 145);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(225, 100);
            btnVentas.TabIndex = 7;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += AbrirVentas;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(0, 121, 107);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(267, 257);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(225, 100);
            btnReportes.TabIndex = 8;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += AbrirReportes;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(120, 120, 120);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(504, 257);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(225, 100);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += Salir;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(31, 59, 87);
            lblResumen.Location = new Point(30, 375);
            lblResumen.Name = "lblResumen";
            lblResumen.Text = "Productos registrados: 0";
            // 
            // barraEstado
            // 
            barraEstado.Items.AddRange(new ToolStripItem[] { lblUsuario, lblServidor, lblEspacio, lblFecha });
            barraEstado.Location = new Point(0, 408);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(760, 22);
            barraEstado.TabIndex = 6;
            // 
            // lblUsuario
            // 
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.Text = "Usuario:";
            // 
            // lblServidor
            // 
            lblServidor.Name = "lblServidor";
            lblServidor.Text = "Conectando...";
            // 
            // lblEspacio
            // 
            lblEspacio.Name = "lblEspacio";
            lblEspacio.Spring = true;
            // 
            // lblFecha
            // 
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(760, 430);
            Controls.Add(lblResumen);
            Controls.Add(btnSalir);
            Controls.Add(btnVentas);
            Controls.Add(btnReportes);
            Controls.Add(btnConsulta);
            Controls.Add(btnClientes);
            Controls.Add(btnProductos);
            Controls.Add(pnlEncabezado);
            Controls.Add(barraEstado);
            Controls.Add(menuPrincipal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuPrincipal;
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TecnoControl - Menú principal";
            Load += FrmPrincipal_Load;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuArchivo;
        private ToolStripMenuItem mnuCerrarSesion;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuMantenimiento;
        private ToolStripMenuItem mnuProductos;
        private ToolStripMenuItem mnuConsultas;
        private ToolStripMenuItem mnuConsultaProductos;
        private ToolStripMenuItem mnuAyuda;
        private ToolStripMenuItem mnuAcercaDe;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnProductos;
        private Button btnConsulta;
        private Button btnClientes;
        private ToolStripMenuItem mnuClientes;
        private Button btnSalir;
        private Button btnVentas;
        private Button btnReportes;
        private ToolStripMenuItem mnuReportes;
        private ToolStripMenuItem mnuVentas;
        private ToolStripMenuItem mnuRegistrarVenta;
        private Label lblResumen;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel lblServidor;
        private ToolStripStatusLabel lblEspacio;
        private ToolStripStatusLabel lblFecha;
        private ToolStripStatusLabel lblUsuario;
    }
}
