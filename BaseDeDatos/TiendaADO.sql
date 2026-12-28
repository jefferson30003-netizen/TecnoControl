/* ============================================================
   TecnoControl - Script de creación de la base de datos TiendaADO
   Proyecto final - Programación III (UAPA)
   Uso: abrir en SQL Server Management Studio y ejecutar (F5).
   Nota: el programa también crea la base de datos automáticamente
   la primera vez que se ejecuta. Todos los datos son ficticios.
   ============================================================ */

IF DB_ID('TiendaADO') IS NULL
    CREATE DATABASE TiendaADO;
GO
USE TiendaADO;
GO

/* ---------- Productos ---------- */
IF OBJECT_ID('dbo.Productos') IS NULL
CREATE TABLE dbo.Productos (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(100)  NOT NULL,
    Categoria  VARCHAR(50)   NOT NULL,
    Precio     DECIMAL(10,2) NOT NULL,
    Stock      INT           NOT NULL
);
GO

/* ---------- Clientes ---------- */
IF OBJECT_ID('dbo.Clientes') IS NULL
CREATE TABLE dbo.Clientes (
    IdCliente  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(100) NOT NULL,
    Cedula     VARCHAR(15)  NOT NULL,
    Telefono   VARCHAR(15)  NULL,
    Correo     VARCHAR(100) NULL,
    Direccion  VARCHAR(150) NULL
);
GO

/* ---------- Usuarios (contraseña guardada como hash PBKDF2-SHA256 + sal) ---------- */
IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE dbo.Usuarios (
    IdUsuario      INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario  VARCHAR(30)   NOT NULL UNIQUE,
    NombreCompleto VARCHAR(100)  NOT NULL,
    Rol            VARCHAR(20)   NOT NULL CHECK (Rol IN ('Administrador','Vendedor')),
    ClaveHash      VARBINARY(32) NOT NULL,
    ClaveSal       VARBINARY(16) NOT NULL,
    Activo         BIT           NOT NULL DEFAULT 1
);
GO

/* ---------- Ventas ---------- */
IF OBJECT_ID('dbo.Ventas') IS NULL
CREATE TABLE dbo.Ventas (
    IdVenta   INT IDENTITY(1,1) PRIMARY KEY,
    Fecha     DATETIME      NOT NULL DEFAULT GETDATE(),
    IdCliente INT           NOT NULL REFERENCES dbo.Clientes(IdCliente),
    IdUsuario INT           NOT NULL REFERENCES dbo.Usuarios(IdUsuario),
    Total     DECIMAL(12,2) NOT NULL CHECK (Total >= 0)
);
GO

/* ---------- Detalle de cada venta ---------- */
IF OBJECT_ID('dbo.DetalleVenta') IS NULL
CREATE TABLE dbo.DetalleVenta (
    IdDetalle      INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta        INT           NOT NULL REFERENCES dbo.Ventas(IdVenta),
    IdProducto     INT           NOT NULL REFERENCES dbo.Productos(IdProducto),
    Cantidad       INT           NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal       DECIMAL(12,2) NOT NULL
);
GO

/* ---------- Datos de prueba (ficticios) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
INSERT INTO dbo.Productos (Nombre, Categoria, Precio, Stock) VALUES
('Laptop HP 15','Computadoras',38500,12),('Laptop Dell Inspiron','Computadoras',42900,8),
('Mouse inalámbrico','Accesorios',850,40),('Teclado mecánico','Accesorios',2750,25),
('Monitor Samsung 24','Monitores',9800,15),('Monitor LG 27','Monitores',14500,6),
('Impresora Epson L3250','Impresoras',11200,10),('Impresora Canon G3160','Impresoras',9950,7),
('Memoria USB 64GB','Almacenamiento',650,60),('Disco SSD 1TB','Almacenamiento',4800,20),
('Audífonos Bluetooth','Accesorios',1950,30),('Router TP-Link','Redes',2300,18);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Clientes)
INSERT INTO dbo.Clientes (Nombre, Cedula, Telefono, Correo, Direccion) VALUES
('María Rodríguez','001-1234567-8','809-555-1234','maria.rodriguez@gmail.com','Santiago'),
('Juan Pérez','031-7654321-0','829-555-4321','juanperez@hotmail.com','La Vega'),
('Ana Martínez','402-2345678-1','849-555-9876','ana.martinez@gmail.com','Santo Domingo'),
('Carlos Gómez','056-8765432-9','809-555-2468','cgomez@outlook.com','Moca');
GO

/* Cuentas de demostración. Las contraseñas NO están en texto plano:
   solo se guarda su hash y su sal. Las claves de prueba están en el manual de usuario. */
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios)
INSERT INTO dbo.Usuarios (NombreUsuario, NombreCompleto, Rol, ClaveHash, ClaveSal) VALUES
('admin',    'Administrador del sistema', 'Administrador', 0x0866B1F60E1B84DB65A6D1EDF039B93A4D32AE9B50CDF5E5565EC6B187CDCD79, 0x949C7379D7404C5296A285AD07193813),
('vendedor', 'Vendedor de tienda',        'Vendedor',      0x82647F7E1662698BBADD019EFD55EAABFE97EE7FB503011F7E1A9400EF4D4ED5, 0x2753E430185B573F45FA626DCEE93C89);
GO
