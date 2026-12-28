using System.Data;
using Microsoft.Data.SqlClient;
using TecnoControl.Entidades;

namespace TecnoControl.Datos
{
    // Capa de acceso a datos de la tabla Clientes
    public class ClienteDAL
    {
        private const string Columnas =
            "IdCliente AS Código, Nombre, Cedula AS Cédula, Telefono AS Teléfono, Correo, Direccion AS Dirección";

        // Lista o busca clientes por nombre o cédula
        public DataTable Buscar(string texto)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = $@"SELECT {Columnas} FROM Clientes
                                WHERE Nombre LIKE @texto OR Cedula LIKE @texto
                                ORDER BY IdCliente";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lista de clientes para el ComboBox de ventas
        public DataTable ListarParaCombo()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdCliente, Nombre + ' (' + Cedula + ')' AS Texto FROM Clientes ORDER BY Nombre", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int Insertar(Cliente c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                string sql = @"INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo, Direccion)
                               VALUES (@nombre, @cedula, @telefono, @correo, @direccion)";
                SqlCommand cmd = new SqlCommand(sql, cn);
                AgregarParametros(cmd, c);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Actualizar(Cliente c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                string sql = @"UPDATE Clientes
                               SET Nombre = @nombre, Cedula = @cedula, Telefono = @telefono,
                                   Correo = @correo, Direccion = @direccion
                               WHERE IdCliente = @id";
                SqlCommand cmd = new SqlCommand(sql, cn);
                AgregarParametros(cmd, c);
                cmd.Parameters.AddWithValue("@id", c.IdCliente);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Clientes WHERE IdCliente = @id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        // Verifica si ya existe otro cliente con la misma cédula
        public bool ExisteCedula(string cedula, int idExcluir)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Clientes WHERE Cedula = @cedula AND IdCliente <> @id", cn);
                cmd.Parameters.AddWithValue("@cedula", cedula);
                cmd.Parameters.AddWithValue("@id", idExcluir);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int Contar()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                return (int)new SqlCommand("SELECT COUNT(*) FROM Clientes", cn).ExecuteScalar();
            }
        }

        private void AgregarParametros(SqlCommand cmd, Cliente c)
        {
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@cedula", c.Cedula);
            cmd.Parameters.AddWithValue("@telefono", c.Telefono);
            cmd.Parameters.AddWithValue("@correo", c.Correo);
            cmd.Parameters.AddWithValue("@direccion", c.Direccion);
        }
    }
}
