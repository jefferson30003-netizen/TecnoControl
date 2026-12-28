using TecnoControl.Datos;
using TecnoControl.Formularios;

namespace TecnoControl
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Preparar la base de datos antes de cualquier pantalla
            try
            {
                Conexion.Inicializar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a SQL Server.\n\n" + ex.Message,
                    "TecnoControl", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Pedir inicio de sesión. Si el usuario cierra sesión, vuelve al login.
            while (true)
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                FrmPrincipal principal = new FrmPrincipal();
                Application.Run(principal);

                if (!principal.CerrarSesionSolicitado) break;
                Sesion.Cerrar();
            }
        }
    }
}
