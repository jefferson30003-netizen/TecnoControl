using TecnoControl.Entidades;

namespace TecnoControl.Datos
{
    // Guarda el usuario que inició sesión mientras el programa está abierto
    public static class Sesion
    {
        public static Usuario Actual { get; set; }

        public static void Cerrar()
        {
            Actual = null;
        }
    }
}
