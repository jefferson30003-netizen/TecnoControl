using TecnoControl.Datos;

namespace TecnoControl.Formularios
{
    // Menú principal del sistema
    public partial class FrmPrincipal : Form
    {
        // Indica a Program.cs si debe volver a mostrar el inicio de sesión
        public bool CerrarSesionSolicitado { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblServidor.Text = $"Servidor: {Conexion.Servidor}   |   Base de datos: TiendaADO";
            lblUsuario.Text = $"Usuario: {Sesion.Actual.NombreCompleto} ({Sesion.Actual.Rol})";
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            AplicarPermisos();
            ActualizarResumen();
        }

        // El vendedor no puede modificar el catálogo de productos ni ver los reportes
        private void AplicarPermisos()
        {
            bool admin = Sesion.Actual.EsAdministrador;
            btnProductos.Enabled = admin;
            mnuProductos.Enabled = admin;
            btnReportes.Enabled = admin;
            mnuReportes.Enabled = admin;
        }

        private void ActualizarResumen()
        {
            try
            {
                var hoy = new VentaDAL().ResumenDeHoy();
                lblResumen.Text = $"Productos: {new ProductoDAL().Contar()}     Clientes: {new ClienteDAL().Contar()}     " +
                                  $"Ventas de hoy: {hoy.cantidad} (RD$ {hoy.monto:N2})";
            }
            catch (Exception ex)
            {
                lblResumen.Text = "No se pudo leer el resumen: " + ex.Message;
            }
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

        private void AbrirVentas(object sender, EventArgs e)
        {
            using (FrmVentas f = new FrmVentas())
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

        private void AbrirReportes(object sender, EventArgs e)
        {
            using (FrmReportes f = new FrmReportes())
            {
                f.ShowDialog(this);
            }
        }

        private void AcercaDe(object sender, EventArgs e)
        {
            MessageBox.Show("TecnoControl\nSistema de gestión para tiendas de computadoras y accesorios\n" +
                "Proyecto final - Programación III (UAPA)\nDesarrollado en C# con ADO.NET y SQL Server.",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CerrarSesion(object sender, EventArgs e)
        {
            CerrarSesionSolicitado = true;
            Close();
        }

        private void Salir(object sender, EventArgs e)
        {
            Close();
        }
    }
}
