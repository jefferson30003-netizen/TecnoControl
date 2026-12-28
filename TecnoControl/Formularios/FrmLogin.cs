using TecnoControl.Datos;
using TecnoControl.Entidades;

namespace TecnoControl.Formularios
{
    // Pantalla de inicio de sesión
    public partial class FrmLogin : Form
    {
        private const int MaxIntentos = 3;
        private int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            lblServidor.Text = $"Servidor: {Conexion.Servidor}";
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            // Validación de campos obligatorios
            if (usuario == "" || clave == "")
            {
                MostrarMensaje("Escriba el usuario y la contraseña.");
                return;
            }

            Usuario u = new UsuarioDAL().Autenticar(usuario, clave);
            if (u == null)
            {
                intentos++;
                txtClave.Clear();
                txtClave.Focus();
                if (intentos >= MaxIntentos)
                {
                    MessageBox.Show("Se superó el número de intentos permitidos. El programa se cerrará.",
                        "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }
                MostrarMensaje($"Usuario o contraseña incorrectos. Intento {intentos} de {MaxIntentos}.");
                return;
            }

            Sesion.Actual = u;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void MostrarMensaje(string texto)
        {
            lblMensaje.Text = texto;
            lblMensaje.Visible = true;
        }
    }
}
