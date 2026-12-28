using System.Data;
using TecnoControl.Datos;

namespace TecnoControl.Formularios
{
    // Reportes: ventas por rango de fechas y productos con existencia baja
    public partial class FrmReportes : Form
    {
        private readonly VentaDAL dal = new VentaDAL();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            BuscarVentas();
            BuscarStock();
        }

        // ============ Ventas por fecha ============
        private void btnBuscarVentas_Click(object sender, EventArgs e)
        {
            BuscarVentas();
        }

        private void BuscarVentas()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha \"Desde\" no puede ser mayor que la fecha \"Hasta\".", "Reportes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = dal.ListarPorFechas(dtpDesde.Value, dtpHasta.Value);
            dgvVentas.DataSource = dt;
            if (dgvVentas.Columns.Contains("Total")) dgvVentas.Columns["Total"].DefaultCellStyle.Format = "N2";
            if (dgvVentas.Columns.Contains("Fecha")) dgvVentas.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";

            decimal total = 0;
            foreach (DataRow f in dt.Rows) total += Convert.ToDecimal(f["Total"]);
            lblResumenVentas.Text = $"Ventas encontradas: {dt.Rows.Count}      Monto total: RD$ {total:N2}";
            dgvDetalleVenta.DataSource = null;
        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["No. Venta"].Value);
            dgvDetalleVenta.DataSource = dal.ListarDetalle(id);
            lblDetalle.Text = $"Detalle de la venta No. {id}";
        }

        // ============ Existencias bajas ============
        private void btnBuscarStock_Click(object sender, EventArgs e)
        {
            BuscarStock();
        }

        private void BuscarStock()
        {
            DataTable dt = dal.ListarStockBajo((int)nudLimite.Value);
            dgvStock.DataSource = dt;
            lblResumenStock.Text = dt.Rows.Count == 0
                ? "No hay productos por debajo del límite indicado."
                : $"Productos que necesitan reposición: {dt.Rows.Count}";
        }
    }
}
