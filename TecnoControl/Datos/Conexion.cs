using Microsoft.Data.SqlClient;

namespace TecnoControl.Datos
{
    // Se encarga de la cadena de conexión y de preparar la base de datos.
    // Se usa autenticación de Windows (Integrated Security): no hay usuario ni
    // contraseña de SQL Server escritos en el código.
    public static class Conexion
    {
        private const string BaseDatos = "TiendaADO";

        // Servidores que se prueban en orden. Se puede indicar otro con la
        // variable de entorno TECNOCONTROL_SERVIDOR.
        private static readonly string[] servidores =
        {
            @".\SQLEXPRESS",
            "localhost",
            @"(localdb)\MSSQLLocalDB"
        };

        public static string Servidor { get; private set; } = "";
        public static string Cadena { get; private set; } = "";

        // Busca el servidor, crea la base de datos y las tablas si no existen
        public static void Inicializar()
        {
            Servidor = BuscarServidor();
            Cadena = $"Server={Servidor};Database={BaseDatos};Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection cn = new SqlConnection(CadenaMaster(Servidor)))
            {
                cn.Open();
                new SqlCommand($"IF DB_ID('{BaseDatos}') IS NULL CREATE DATABASE {BaseDatos};", cn).ExecuteNonQuery();
            }

            using (SqlConnection cn = new SqlConnection(Cadena))
            {
                cn.Open();
                Ejecutar(cn, @"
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
END");

                Ejecutar(cn, @"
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
END");

                CrearTablaUsuarios(cn);
            }
        }

        // Tabla de usuarios: la contraseña se guarda como hash + sal (VARBINARY)
        private static void CrearTablaUsuarios(SqlConnection cn)
        {
            Ejecutar(cn, @"
IF OBJECT_ID('dbo.Usuarios') IS NULL
    CREATE TABLE dbo.Usuarios (
        IdUsuario      INT IDENTITY(1,1) PRIMARY KEY,
        NombreUsuario  VARCHAR(30)   NOT NULL UNIQUE,
        NombreCompleto VARCHAR(100)  NOT NULL,
        Rol            VARCHAR(20)   NOT NULL CHECK (Rol IN ('Administrador','Vendedor')),
        ClaveHash      VARBINARY(32) NOT NULL,
        ClaveSal       VARBINARY(16) NOT NULL,
        Activo         BIT           NOT NULL DEFAULT 1
    );");

            // Cuentas de demostración con datos ficticios (solo si la tabla está vacía)
            int total = (int)new SqlCommand("SELECT COUNT(*) FROM dbo.Usuarios", cn).ExecuteScalar();
            if (total == 0)
            {
                UsuarioDAL dal = new UsuarioDAL();
                dal.Crear(cn, "admin", "Administrador del sistema", "Administrador", "Admin2026*");
                dal.Crear(cn, "vendedor", "Vendedor de tienda", "Vendedor", "Ventas2026*");
            }
        }

        private static void Ejecutar(SqlConnection cn, string sql)
        {
            new SqlCommand(sql, cn).ExecuteNonQuery();
        }

        private static string CadenaMaster(string servidor)
        {
            return $"Server={servidor};Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;";
        }

        private static string BuscarServidor()
        {
            List<string> lista = new List<string>();
            string variable = Environment.GetEnvironmentVariable("TECNOCONTROL_SERVIDOR");
            if (!string.IsNullOrWhiteSpace(variable)) lista.Add(variable);
            lista.AddRange(servidores);

            foreach (string s in lista)
            {
                try
                {
                    using (SqlConnection cn = new SqlConnection(CadenaMaster(s)))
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
