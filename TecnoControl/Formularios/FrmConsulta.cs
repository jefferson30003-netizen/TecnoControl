using TecnoControl.Datos;

namespace TecnoControl.Formularios
{
    // Consulta de productos por nombre y categoría
    public partial class FrmConsulta : Form
    {
        private readonly ProductoDAL dal = new ProductoDAL();

        public FrmConsulta()
        {
            InitializeComponent();
        }

        private void FrmConsulta_Load(object sender, EventArgs e)
        {
            cboCategoria.Items.Add("Todas");
            foreach (string c in dal.ListarCategorias())
            {
                cboCategoria.Items.Add(c);
            }
            cboCategoria.SelectedIndex = 0;
            Consultar();
        }

        private void Consultar()
        {
            dgvResultado.DataSource = dal.Buscar(txtNombre.Text.Trim(), cboCategoria.Text);
            lblTotal.Text = $"Registros encontrados: {dgvResultado.Rows.Count}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cboCategoria.SelectedIndex = 0;
            Consultar();
        }
    }
}
