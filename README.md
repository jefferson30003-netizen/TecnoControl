# TecnoControl

Sistema de gestión para tiendas de computadoras y accesorios.
Proyecto final de **Programación III** — Universidad Abierta para Adultos (UAPA), trimestre noviembre 2026 – enero 2027.

## Descripción

Muchas tiendas pequeñas de computadoras llevan el control de sus productos, clientes y ventas en cuadernos o en hojas de Excel. Eso provoca errores en los precios, equipos que se agotan sin que nadie lo note y pérdida de tiempo al buscar información.

**TecnoControl** es una aplicación de escritorio que centraliza esa información en una base de datos de SQL Server. Permite registrar productos y clientes, realizar ventas que descuentan automáticamente las existencias y consultar reportes de ventas y de productos con existencia baja.

## Funcionalidades principales

- Inicio de sesión con usuario y contraseña. Las contraseñas se guardan cifradas (PBKDF2-SHA256 con sal), nunca en texto plano. Se bloquea el acceso después de 3 intentos fallidos.
- Dos roles: **Administrador** (acceso completo) y **Vendedor** (ventas, clientes y consulta).
- Mantenimiento de **productos**: registrar, consultar, actualizar y eliminar (CRUD).
- Mantenimiento de **clientes** con búsqueda por nombre o cédula.
- Registro de **ventas** con varios productos, cálculo del total y descuento automático del stock dentro de una transacción.
- **Consulta** de productos por nombre o categoría.
- **Reportes**: ventas por rango de fechas (con su detalle) y productos con existencia baja.
- Validaciones de campos obligatorios, formatos (cédula, teléfono, correo), rangos y cédulas duplicadas.

## Tecnologías utilizadas

| Herramienta | Uso |
|---|---|
| C# con .NET 8 y Windows Forms | Lenguaje e interfaz de escritorio |
| ADO.NET (Microsoft.Data.SqlClient 5.2.2) | Conexión y consultas a la base de datos |
| SQL Server Express | Gestor de base de datos |
| SQL Server Management Studio | Administración de la base de datos |
| Visual Studio 2022 / 2026 | Entorno de desarrollo |
| Git y GitHub | Control de versiones |

## Requisitos previos

- Windows 10 u 11.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) o superior.
- SQL Server Express (instancia `.\SQLEXPRESS`), SQL Server local o LocalDB.
- Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET**.

## Instalación y ejecución

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/<usuario>/TecnoControl.git
   ```
2. Abrir `TecnoControl.sln` en Visual Studio.
3. Visual Studio restaura automáticamente el paquete NuGet `Microsoft.Data.SqlClient`.
4. Presionar **F5** para compilar y ejecutar.
5. La primera vez, el programa crea la base de datos `TiendaADO`, sus tablas, datos de prueba y las cuentas de demostración.

**Opcional:** la base de datos también se puede crear manualmente ejecutando `BaseDeDatos/TiendaADO.sql` en SQL Server Management Studio.

## Configuración

- La conexión usa **autenticación de Windows** (`Integrated Security=True`), por lo que no hay usuarios ni contraseñas de SQL Server escritos en el código.
- El programa busca el servidor en este orden: `.\SQLEXPRESS`, `localhost` y `(localdb)\MSSQLLocalDB`.
- Para usar otro servidor, se define la variable de entorno `TECNOCONTROL_SERVIDOR` con su nombre, por ejemplo:
  ```
  setx TECNOCONTROL_SERVIDOR "MIPC\SQLEXPRESS"
  ```
- Las cuentas de demostración usan datos ficticios. Sus contraseñas están en el manual de usuario (carpeta `Documentacion`).

## Estructura del proyecto

```
TecnoControl/
├── TecnoControl.sln              Solución de Visual Studio
├── README.md                     Este archivo
├── .gitignore                    Archivos que no se suben al repositorio
├── BaseDeDatos/
│   └── TiendaADO.sql             Script para crear la base de datos
├── Documentacion/                Informe técnico y manual de usuario
└── TecnoControl/
    ├── Program.cs                Punto de entrada: base de datos → login → menú
    ├── TecnoControl.csproj       Proyecto .NET 8 Windows Forms
    ├── Entidades/                Clases del dominio (Producto, Cliente, Usuario, Venta)
    ├── Datos/                    Capa de acceso a datos (DAL), conexión, seguridad y sesión
    └── Formularios/              Pantallas del sistema (login, menú, productos, clientes,
                                  ventas, consulta y reportes)
```

## Pruebas

Las pruebas funcionales se ejecutaron de forma manual sobre la aplicación, siguiendo la matriz de pruebas del informe técnico:

| ID | Escenario | Resultado |
|---|---|---|
| P-01 | Inicio de sesión con credenciales válidas e inválidas | Aprobada |
| P-02 | Registro de un producto y de un cliente | Aprobada |
| P-03 | Validación de campos obligatorios y formatos | Aprobada |
| P-04 | Edición de un registro existente | Aprobada |
| P-05 | Búsqueda y reportes | Aprobada |
| P-06 | Venta con descuento de stock | Aprobada |
| P-07 | Venta con cantidad mayor al stock | Aprobada |
| P-08 | Restricción de permisos del vendedor | Aprobada |

El detalle con los datos usados y las capturas está en el capítulo de pruebas del informe.

## Integrantes

| Integrante | Matrícula | Responsabilidades |
|---|---|---|
| José Jefferson Cepeda Guzmán | 100082300 | Coordinación, desarrollo de la lógica y la base de datos, interfaz |
| Abian De Peña Ferreyra | 100098750 | Pruebas, documentación y diseño de la presentación |

## Documentación

- Informe técnico: `Documentacion/Informe_Tecnico_TecnoControl.pdf`
- Manual de usuario: `Documentacion/Manual_de_Usuario_TecnoControl.pdf`
- Video de demostración: *(enlace de Google Drive)*
