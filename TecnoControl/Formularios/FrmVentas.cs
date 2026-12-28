using System.Data;
using TecnoControl.Datos;
using TecnoControl.Entidades;

namespace TecnoControl.Formularios
{
    // Registro de ventas: cliente + productos + descuento automático del stock
    public partial class FrmVentas : Form
    {
        private readonly VentaDAL ventaDal = new VentaDAL();
        private readonly List<DetalleVenta> carrito = new List<DetalleVenta>();

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            lblFecha.Text = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy");
            lblVendedor.Text = "Vendedor: " + Sesion.Actual.NombreCompleto;
            CargarClientes();
            CargarProductos();
            Limpiar();
        }

        private void CargarClientes()
        {
            cboCliente.DataSource = new ClienteDAL().ListarParaCombo();
            cboCliente.DisplayMember = "Texto";
            cboCliente.ValueMember = "IdCliente";
            cboCliente.SelectedIndex = -1;
        }

        private void CargarProductos()
        {
            cboProducto.DataSource = new ProductoDAL().ListarDisponibles();
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "IdProducto";
            cboProducto.SelectedIndex = -1;
            MostrarDatosProducto();
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarDatosProducto();
        }

        // Muestra precio y existencia disponible (restando lo que ya está en el carrito)
        private void MostrarDatosProducto()
        {
            if (cboProducto.SelectedItem is DataRowView fila)
            {
                int id = Convert.ToInt32(fila["IdProducto"]);
                lblPrecio.Text = "Precio: RD$ " + Convert.ToDecimal(fila["Precio"]).ToString("N2");
                lblDisponible.Text = "Disponible: " + Disponible(id, Convert.ToInt32(fila["Stock"]));
            }
            else
            {
                lblPrecio.Text = "Precio: -";
                lblDisponible.Text = "Disponible: -";
            }
        }

        private int Disponible(int idProducto, int stock)
        {
            DetalleVenta enCarrito = carrito.Find(d => d.IdProducto == idProducto);
            return stock - (enCarrito?.Cantidad ?? 0);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!(cboProducto.SelectedItem is DataRowView fila))
            {
                Aviso("Seleccione un producto.");
                return;
            }

            int id = Convert.ToInt32(fila["IdProducto"]);
            int cantidad = (int)nudCantidad.Value;
            int disponible = Disponible(id, Convert.ToInt32(fila["Stock"]));

            if (cantidad <= 0)
            {
                Aviso("La cantidad debe ser mayor que cero.");
                return;
            }
            if (cantidad > disponible)
            {
                Aviso($"Solo hay {disponible} unidad(es) disponibles de este producto.");
                return;
            }

            DetalleVenta existente = carrito.Find(d => d.IdProducto == id);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    IdProducto = id,
                    NombreProducto = fila["Nombre"].ToString(),
                    Cantidad = cantidad,
                    PrecioUnitario = Convert.ToDecimal(fila["Precio"])
                });
            }
            nudCantidad.Value = 1;
            MostrarCarrito();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                Aviso("Seleccione en la tabla el producto que desea quitar.");
                return;
            }
            carrito.RemoveAt(dgvDetalle.CurrentRow.Index);
            MostrarCarrito();
        }

        private void MostrarCarrito()
        {
            dgvDetalle.Rows.Clear();
            foreach (DetalleVenta d in carrito)
            {
                dgvDetalle.Rows.Add(d.IdProducto, d.NombreProducto, d.PrecioUnitario.ToString("N2"),
                    d.Cantidad, d.Subtotal.ToString("N2"));
            }
            lblTotal.Text = "Total: RD$ " + carrito.Sum(d => d.Subtotal).ToString("N2");
            MostrarDatosProducto();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones antes de guardar
            if (cboCliente.SelectedValue == null)
            {
                Aviso("Seleccione el cliente de la venta.");
                return;
            }
            if (carrito.Count == 0)
            {
                Aviso("Agregue al menos un producto a la venta.");
                return;
            }

            decimal total = carrito.Sum(d => d.Subtotal);
            DialogResult r = MessageBox.Show($"¿Registrar la venta por RD$ {total:N2}?", "Confirmar venta",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            Venta v = new Venta
            {
                Fecha = DateTime.Now,
                IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                IdUsuario = Sesion.Actual.IdUsuario,
                Total = total,
                Detalles = carrito
            };

            try
            {
                int numero = ventaDal.Registrar(v);
                MessageBox.Show($"Venta No. {numero} registrada correctamente.\nTotal: RD$ {total:N2}",
                    "Venta registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarProductos();
            }
            catch (InvalidOperationException ex)
            {
                // Otro usuario pudo vender el producto antes; no se guardó nada
                Aviso(ex.Message + "\nLa venta no se guardó.");
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al registrar la venta:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            carrito.Clear();
            cboCliente.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            nudCantidad.Value = 1;
            MostrarCarrito();
        }

        private static void Aviso(string texto)
        {
            MessageBox.Show(texto, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
