using Microsoft.Data.SqlClient;
using TecnoControl.Datos;
using TecnoControl.Entidades;

namespace TecnoControl.Formularios
{
    // Formulario de clientes con acceso a datos
    public partial class FrmClientes : Form
    {
        private readonly ClienteDAL dal = new ClienteDAL();

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
            Limpiar();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = dal.Buscar(txtBuscar.Text.Trim());
            lblTotal.Text = $"Total de clientes: {dgvClientes.Rows.Count}";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            txtCodigo.Text = fila.Cells["Código"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtCedula.Text = fila.Cells["Cédula"].Value.ToString();
            txtTelefono.Text = fila.Cells["Teléfono"].Value.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
            txtDireccion.Text = fila.Cells["Dirección"].Value.ToString();

            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            dal.Insertar(LeerCliente());
            MessageBox.Show("Cliente guardado correctamente.", "Guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Refrescar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || !Validar()) return;
            dal.Actualizar(LeerCliente());
            MessageBox.Show("Cliente actualizado correctamente.", "Actualizar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Refrescar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "") return;
            DialogResult r = MessageBox.Show($"¿Desea eliminar al cliente \"{txtNombre.Text}\"?",
                "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                try
                {
                    dal.Eliminar(int.Parse(txtCodigo.Text));
                    MessageBox.Show("Cliente eliminado correctamente.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Refrescar();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    // 547 = conflicto con una llave foránea: tiene ventas registradas
                    MessageBox.Show("No se puede eliminar el cliente porque tiene ventas registradas.",
                        "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private Cliente LeerCliente()
        {
            return new Cliente
            {
                IdCliente = txtCodigo.Text == "" ? 0 : int.Parse(txtCodigo.Text),
                Nombre = txtNombre.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };
        }

        private bool Validar()
        {
            if (txtNombre.Text.Trim() == "" || txtCedula.Text.Trim() == "")
            {
                MessageBox.Show("Complete el nombre y la cédula.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Refrescar()
        {
            CargarClientes();
            Limpiar();
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvClientes.ClearSelection();
            txtNombre.Focus();
        }
    }
}
