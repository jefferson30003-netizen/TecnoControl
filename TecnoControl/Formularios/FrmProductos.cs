using Microsoft.Data.SqlClient;
using TecnoControl.Datos;
using TecnoControl.Entidades;

namespace TecnoControl.Formularios
{
    // Formulario CRUD de productos: Crear, Leer, Actualizar y Eliminar
    public partial class FrmProductos : Form
    {
        private readonly ProductoDAL dal = new ProductoDAL();

        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarProductos();
            Limpiar();
        }

        // ================== READ ==================
        private void CargarProductos()
        {
            dgvProductos.DataSource = dal.Buscar(txtBuscar.Text.Trim(), "Todas");
            lblTotal.Text = $"Total de productos: {dgvProductos.Rows.Count}";
        }

        private void CargarCategorias()
        {
            string actual = cboCategoria.Text;
            cboCategoria.Items.Clear();
            foreach (string c in dal.ListarCategorias())
            {
                cboCategoria.Items.Add(c);
            }
            cboCategoria.Text = actual;
        }

        // Al hacer clic en una fila, sus datos pasan a los campos
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
            txtCodigo.Text = fila.Cells["Código"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            cboCategoria.Text = fila.Cells["Categoría"].Value.ToString();
            nudPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value);
            nudStock.Value = Convert.ToInt32(fila.Cells["Stock"].Value);

            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // ================== CREATE ==================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            dal.Insertar(LeerProducto());
            MessageBox.Show("Producto guardado correctamente.", "Guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Refrescar();
        }

        // ================== UPDATE ==================
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Actualizar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validar()) return;

            dal.Actualizar(LeerProducto());
            MessageBox.Show("Producto actualizado correctamente.", "Actualizar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Refrescar();
        }

        // ================== DELETE ==================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show($"¿Desea eliminar el producto \"{txtNombre.Text}\"?",
                "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                try
                {
                    dal.Eliminar(int.Parse(txtCodigo.Text));
                    MessageBox.Show("Producto eliminado correctamente.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Refrescar();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    // 547 = conflicto con una llave foránea: tiene ventas registradas
                    MessageBox.Show("No se puede eliminar el producto porque tiene ventas registradas.",
                        "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        // ================== MÉTODOS DE APOYO ==================
        private Producto LeerProducto()
        {
            return new Producto
            {
                IdProducto = txtCodigo.Text == "" ? 0 : int.Parse(txtCodigo.Text),
                Nombre = txtNombre.Text.Trim(),
                Categoria = cboCategoria.Text.Trim(),
                Precio = nudPrecio.Value,
                Stock = (int)nudStock.Value
            };
        }

        // Validaciones de campos obligatorios y rangos
        private bool Validar()
        {
            if (txtNombre.Text.Trim() == "" || cboCategoria.Text.Trim() == "")
            {
                MessageBox.Show("Complete el nombre y la categoría.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (txtNombre.Text.Trim().Length < 3)
            {
                MessageBox.Show("El nombre del producto debe tener al menos 3 caracteres.", "Datos no válidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que cero.", "Datos no válidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrecio.Focus();
                return false;
            }
            return true;
        }

        private void Refrescar()
        {
            CargarCategorias();
            CargarProductos();
            Limpiar();
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            cboCategoria.Text = "";
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvProductos.ClearSelection();
            txtNombre.Focus();
        }
    }
}
