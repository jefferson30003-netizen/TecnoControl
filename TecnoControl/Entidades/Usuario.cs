namespace TecnoControl.Entidades
{
    // Representa un usuario del sistema (no guarda la contraseña, solo su hash)
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }

        public bool EsAdministrador => Rol == "Administrador";
    }
}
