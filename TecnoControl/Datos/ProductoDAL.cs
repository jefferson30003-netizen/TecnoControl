using System.Data;
using Microsoft.Data.SqlClient;
using TecnoControl.Entidades;

namespace TecnoControl.Datos
{
    // Capa de acceso a datos: aquí están todas las operaciones del CRUD
    public class ProductoDAL
    {
        private const string Columnas =
            "IdProducto AS Código, Nombre, Categoria AS Categoría, Precio, Stock";

        // READ: lista todos los productos
        public DataTable Listar()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter($"SELECT {Columnas} FROM Productos ORDER BY IdProducto", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // READ: busca productos por nombre y categoría
        public DataTable Buscar(string nombre, string categoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = $@"SELECT {Columnas} FROM Productos
                                WHERE Nombre LIKE @nombre
                                  AND (@categoria = 'Todas' OR Categoria = @categoria)
                                ORDER BY IdProducto";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nombre", "%" + nombre + "%");
                cmd.Parameters.AddWithValue("@categoria", categoria);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lista las categorías para los ComboBox (DataReader)
        public List<string> ListarCategorias()
        {
            List<string> lista = new List<string>();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Categoria FROM Productos ORDER BY Categoria", cn);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(dr.GetString(0));
                    }
                }
            }
            return lista;
        }

        // CREATE: inserta un producto nuevo
        public int Insertar(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                string sql = @"INSERT INTO Productos (Nombre, Categoria, Precio, Stock)
                               VALUES (@nombre, @categoria, @precio, @stock)";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@categoria", p.Categoria);
                cmd.Parameters.AddWithValue("@precio", p.Precio);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                return cmd.ExecuteNonQuery();
            }
        }

        // UPDATE: modifica un producto existente
        public int Actualizar(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                string sql = @"UPDATE Productos
                               SET Nombre = @nombre, Categoria = @categoria, Precio = @precio, Stock = @stock
                               WHERE IdProducto = @id";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@categoria", p.Categoria);
                cmd.Parameters.AddWithValue("@precio", p.Precio);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                cmd.Parameters.AddWithValue("@id", p.IdProducto);
                return cmd.ExecuteNonQuery();
            }
        }

        // DELETE: elimina un producto
        public int Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Productos WHERE IdProducto = @id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        // Productos con existencia, para el formulario de ventas
        public DataTable ListarDisponibles()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdProducto, Nombre, Precio, Stock FROM Productos WHERE Stock > 0 ORDER BY Nombre", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Cuenta los productos (para el menú principal)
        public int Contar()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                return (int)new SqlCommand("SELECT COUNT(*) FROM Productos", cn).ExecuteScalar();
            }
        }
    }
}
