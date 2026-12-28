using System.Data;
using Microsoft.Data.SqlClient;
using TecnoControl.Entidades;

namespace TecnoControl.Datos
{
    // Acceso a datos de las ventas y sus reportes
    public class VentaDAL
    {
        // Registra la venta completa dentro de una transacción:
        // si un producto no tiene existencia suficiente, no se guarda nada.
        public int Registrar(Venta v)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                using (SqlTransaction tr = cn.BeginTransaction())
                {
                    try
                    {
                        string sqlVenta = @"INSERT INTO Ventas (Fecha, IdCliente, IdUsuario, Total)
                                            OUTPUT INSERTED.IdVenta
                                            VALUES (@fecha, @cliente, @usuario, @total)";
                        SqlCommand cmdVenta = new SqlCommand(sqlVenta, cn, tr);
                        cmdVenta.Parameters.AddWithValue("@fecha", v.Fecha);
                        cmdVenta.Parameters.AddWithValue("@cliente", v.IdCliente);
                        cmdVenta.Parameters.AddWithValue("@usuario", v.IdUsuario);
                        cmdVenta.Parameters.AddWithValue("@total", v.Total);
                        int idVenta = (int)cmdVenta.ExecuteScalar();

                        foreach (DetalleVenta d in v.Detalles)
                        {
                            // Descuenta el stock solo si alcanza
                            SqlCommand cmdStock = new SqlCommand(
                                @"UPDATE Productos SET Stock = Stock - @cantidad
                                  WHERE IdProducto = @id AND Stock >= @cantidad", cn, tr);
                            cmdStock.Parameters.AddWithValue("@cantidad", d.Cantidad);
                            cmdStock.Parameters.AddWithValue("@id", d.IdProducto);
                            if (cmdStock.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException(
                                    $"No hay existencia suficiente de \"{d.NombreProducto}\".");
                            }

                            SqlCommand cmdDet = new SqlCommand(
                                @"INSERT INTO DetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal)
                                  VALUES (@venta, @producto, @cantidad, @precio, @subtotal)", cn, tr);
                            cmdDet.Parameters.AddWithValue("@venta", idVenta);
                            cmdDet.Parameters.AddWithValue("@producto", d.IdProducto);
                            cmdDet.Parameters.AddWithValue("@cantidad", d.Cantidad);
                            cmdDet.Parameters.AddWithValue("@precio", d.PrecioUnitario);
                            cmdDet.Parameters.AddWithValue("@subtotal", d.Subtotal);
                            cmdDet.ExecuteNonQuery();
                        }

                        tr.Commit();
                        return idVenta;
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
        }

        // Reporte: ventas entre dos fechas
        public DataTable ListarPorFechas(DateTime desde, DateTime hasta)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = @"SELECT v.IdVenta AS [No. Venta], v.Fecha, c.Nombre AS Cliente,
                                      u.NombreCompleto AS Vendedor, v.Total
                               FROM Ventas v
                               INNER JOIN Clientes c ON c.IdCliente = v.IdCliente
                               INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                               WHERE v.Fecha >= @desde AND v.Fecha < @hasta
                               ORDER BY v.Fecha DESC";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@desde", desde.Date);
                cmd.Parameters.AddWithValue("@hasta", hasta.Date.AddDays(1));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Productos vendidos en una venta
        public DataTable ListarDetalle(int idVenta)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = @"SELECT p.Nombre AS Producto, d.Cantidad, d.PrecioUnitario AS Precio, d.Subtotal
                               FROM DetalleVenta d
                               INNER JOIN Productos p ON p.IdProducto = d.IdProducto
                               WHERE d.IdVenta = @id";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idVenta);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Reporte: productos con existencia igual o menor al límite
        public DataTable ListarStockBajo(int limite)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = @"SELECT IdProducto AS Código, Nombre, Categoria AS Categoría, Stock
                               FROM Productos WHERE Stock <= @limite ORDER BY Stock, Nombre";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@limite", limite);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Para el resumen del menú: cantidad y monto vendido hoy
        public (int cantidad, decimal monto) ResumenDeHoy()
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*), ISNULL(SUM(Total), 0) FROM Ventas
                      WHERE Fecha >= CAST(GETDATE() AS DATE)", cn);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    dr.Read();
                    return (dr.GetInt32(0), dr.GetDecimal(1));
                }
            }
        }
    }
}
