using Microsoft.Data.SqlClient;
using TecnoControl.Entidades;

namespace TecnoControl.Datos
{
    // Acceso a datos de la tabla Usuarios
    public class UsuarioDAL
    {
        // Devuelve el usuario si el nombre y la contraseña son correctos; si no, null
        public Usuario Autenticar(string nombreUsuario, string clave)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                string sql = @"SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, ClaveHash, ClaveSal
                               FROM Usuarios WHERE NombreUsuario = @usuario AND Activo = 1";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;

                    byte[] hash = (byte[])dr["ClaveHash"];
                    byte[] sal = (byte[])dr["ClaveSal"];
                    if (!Seguridad.Verificar(clave, sal, hash)) return null;

                    return new Usuario
                    {
                        IdUsuario = dr.GetInt32(0),
                        NombreUsuario = dr.GetString(1),
                        NombreCompleto = dr.GetString(2),
                        Rol = dr.GetString(3)
                    };
                }
            }
        }

        // Crea un usuario guardando solo el hash y la sal de su contraseña
        public void Crear(SqlConnection cn, string nombreUsuario, string nombreCompleto, string rol, string clave)
        {
            byte[] sal = Seguridad.GenerarSal();
            byte[] hash = Seguridad.CalcularHash(clave, sal);
            string sql = @"INSERT INTO Usuarios (NombreUsuario, NombreCompleto, Rol, ClaveHash, ClaveSal, Activo)
                           VALUES (@usuario, @nombre, @rol, @hash, @sal, 1)";
            SqlCommand cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
            cmd.Parameters.AddWithValue("@nombre", nombreCompleto);
            cmd.Parameters.AddWithValue("@rol", rol);
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.Parameters.AddWithValue("@sal", sal);
            cmd.ExecuteNonQuery();
        }
    }
}
