using TecnoControl.Datos;

namespace TecnoControl.Formularios
{
    // Menú principal del sistema
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                Conexion.Inicializar();
                lblServidor.Text = $"Servidor: {Conexion.Servidor}   |   Base de datos: TiendaADO";
                ActualizarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a SQL Server.\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void ActualizarResumen()
        {
            lblResumen.Text = $"Productos registrados: {new ProductoDAL().Contar()}      Clientes registrados: {new ClienteDAL().Contar()}";
        }

        private void AbrirProductos(object sender, EventArgs e)
        {
            using (FrmProductos f = new FrmProductos())
            {
                f.ShowDialog(this);
            }
            ActualizarResumen();
        }

        private void AbrirClientes(object sender, EventArgs e)
        {
            using (FrmClientes f = new FrmClientes())
            {
                f.ShowDialog(this);
            }
            ActualizarResumen();
        }

        private void AbrirConsulta(object sender, EventArgs e)
        {
            using (FrmConsulta f = new FrmConsulta())
            {
                f.ShowDialog(this);
            }
        }

        private void AcercaDe(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de Tienda\nProyecto final - Programación III\nDesarrollado en C# con ADO.NET y SQL Server.",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Salir(object sender, EventArgs e)
        {
            Close();
        }
    }
}
