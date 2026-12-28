namespace TecnoControl.Formularios
{
    partial class FrmLogin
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
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            chkMostrar = new CheckBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            lblMensaje = new Label();
            lblServidor = new Label();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            //
            // pnlEncabezado
            //
            pnlEncabezado.BackColor = Color.FromArgb(31, 59, 87);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(420, 90);
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(24, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "TecnoControl";
            //
            // lblSubtitulo
            //
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.FromArgb(189, 215, 238);
            lblSubtitulo.Location = new Point(28, 55);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Inicio de sesión";
            //
            // lblUsuario
            //
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F);
            lblUsuario.Location = new Point(40, 115);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario:";
            //
            // txtUsuario
            //
            txtUsuario.Font = new Font("Segoe UI", 11F);
            txtUsuario.Location = new Point(40, 138);
            txtUsuario.MaxLength = 30;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(340, 27);
            txtUsuario.TabIndex = 0;
            //
            // lblClave
            //
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 10F);
            lblClave.Location = new Point(40, 180);
            lblClave.Name = "lblClave";
            lblClave.Text = "Contraseña:";
            //
            // txtClave
            //
            txtClave.Font = new Font("Segoe UI", 11F);
            txtClave.Location = new Point(40, 203);
            txtClave.MaxLength = 50;
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(340, 27);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            //
            // chkMostrar
            //
            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Segoe UI", 9F);
            chkMostrar.Location = new Point(40, 238);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.TabIndex = 2;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            //
            // lblMensaje
            //
            lblMensaje.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMensaje.ForeColor = Color.FromArgb(198, 40, 40);
            lblMensaje.Location = new Point(40, 265);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(340, 36);
            lblMensaje.Visible = false;
            //
            // btnIngresar
            //
            btnIngresar.BackColor = Color.FromArgb(46, 117, 182);
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(40, 305);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(165, 40);
            btnIngresar.TabIndex = 3;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            //
            // btnSalir
            //
            btnSalir.BackColor = Color.FromArgb(120, 120, 120);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(215, 305);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(165, 40);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            //
            // lblServidor
            //
            lblServidor.AutoSize = true;
            lblServidor.Font = new Font("Segoe UI", 8F);
            lblServidor.ForeColor = Color.Gray;
            lblServidor.Location = new Point(40, 362);
            lblServidor.Name = "lblServidor";
            lblServidor.Text = "Servidor:";
            //
            // FrmLogin
            //
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(420, 390);
            Controls.Add(lblServidor);
            Controls.Add(btnSalir);
            Controls.Add(btnIngresar);
            Controls.Add(lblMensaje);
            Controls.Add(chkMostrar);
            Controls.Add(txtClave);
            Controls.Add(lblClave);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TecnoControl - Inicio de sesión";
            Load += FrmLogin_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private CheckBox chkMostrar;
        private Button btnIngresar;
        private Button btnSalir;
        private Label lblMensaje;
        private Label lblServidor;
    }
}
