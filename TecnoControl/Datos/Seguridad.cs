using System.Security.Cryptography;

namespace TecnoControl.Datos
{
    // Cifrado de contraseñas: nunca se guardan en texto plano.
    // Se usa PBKDF2 con SHA-256, una sal aleatoria por usuario y 100,000 iteraciones.
    public static class Seguridad
    {
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;
        private const int Iteraciones = 100_000;

        public static byte[] GenerarSal()
        {
            return RandomNumberGenerator.GetBytes(TamanoSal);
        }

        public static byte[] CalcularHash(string clave, byte[] sal)
        {
            return Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
        }

        // Compara en tiempo constante para no dar pistas sobre la contraseña
        public static bool Verificar(string clave, byte[] sal, byte[] hashGuardado)
        {
            byte[] hash = CalcularHash(clave, sal);
            return CryptographicOperations.FixedTimeEquals(hash, hashGuardado);
        }
    }
}
