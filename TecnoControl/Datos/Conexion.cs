using Microsoft.Data.SqlClient;

namespace TecnoControl.Datos
{
    // Se encarga de la cadena de conexión y de preparar la base de datos
    public static class Conexion
    {
        private const string BaseDatos = "TiendaADO";

        private static readonly string[] servidores =
        {
            @".\SQLEXPRESS",
            "localhost",
            @"(localdb)\MSSQLLocalDB"
        };

        public static string Servidor { get; private set; } = "";
        public static string Cadena { get; private set; } = "";

        // Busca el servidor, crea la base de datos y la tabla si no existen
        public static void Inicializar()
        {
            Servidor = BuscarServidor();
            Cadena = $"Server={Servidor};Database={BaseDatos};Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection cn = new SqlConnection($"Server={Servidor};Database=master;Integrated Security=True;TrustServerCertificate=True;"))
            {
                cn.Open();
                new SqlCommand($"IF DB_ID('{BaseDatos}') IS NULL CREATE DATABASE {BaseDatos};", cn).ExecuteNonQuery();
            }

            using (SqlConnection cn = new SqlConnection(Cadena))
            {
                cn.Open();
                string sql = @"
IF OBJECT_ID('dbo.Productos') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        IdProducto INT IDENTITY(1,1) PRIMARY KEY,
        Nombre     VARCHAR(100)  NOT NULL,
        Categoria  VARCHAR(50)   NOT NULL,
        Precio     DECIMAL(10,2) NOT NULL,
        Stock      INT           NOT NULL
    );
    INSERT INTO dbo.Productos (Nombre, Categoria, Precio, Stock) VALUES
    ('Laptop HP 15','Computadoras',38500,12),('Mouse inalámbrico','Accesorios',850,40),
    ('Teclado mecánico','Accesorios',2750,25),('Monitor Samsung 24','Monitores',9800,15),
    ('Impresora Epson L3250','Impresoras',11200,10),('Disco SSD 1TB','Almacenamiento',4800,20);
END";
                new SqlCommand(sql, cn).ExecuteNonQuery();

                string sqlClientes = @"
IF OBJECT_ID('dbo.Clientes') IS NULL
BEGIN
    CREATE TABLE dbo.Clientes (
        IdCliente  INT IDENTITY(1,1) PRIMARY KEY,
        Nombre     VARCHAR(100) NOT NULL,
        Cedula     VARCHAR(15)  NOT NULL,
        Telefono   VARCHAR(15)  NULL,
        Correo     VARCHAR(100) NULL,
        Direccion  VARCHAR(150) NULL
    );
    INSERT INTO dbo.Clientes (Nombre, Cedula, Telefono, Correo, Direccion) VALUES
    ('María Rodríguez','001-1234567-8','809-555-1234','maria.rodriguez@gmail.com','Santiago'),
    ('Juan Pérez','031-7654321-0','829-555-4321','juanperez@hotmail.com','La Vega'),
    ('Ana Martínez','402-2345678-1','849-555-9876','ana.martinez@gmail.com','Santo Domingo'),
    ('Carlos Gómez','056-8765432-9','809-555-2468','cgomez@outlook.com','Moca');
END";
                new SqlCommand(sqlClientes, cn).ExecuteNonQuery();
            }
        }

        private static string BuscarServidor()
        {
            foreach (string s in servidores)
            {
                try
                {
                    using (SqlConnection cn = new SqlConnection($"Server={s};Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"))
                    {
                        cn.Open();
                        return s;
                    }
                }
                catch { }
            }
            throw new Exception("No se encontró ningún servidor SQL Server disponible.");
        }
    }
}
