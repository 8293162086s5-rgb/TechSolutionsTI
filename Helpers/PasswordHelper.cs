using System.Security.Cryptography;
using System.Text;

namespace TechSolutionsTI.Helpers
{
    /// <summary>
    /// Clase de utilidad para cifrar y verificar contraseñas.
    /// Usa SHA256 para transformar el texto plano en un hash irreversible.
    /// </summary>
    public static class PasswordHelper
    {
        // Convierte una contraseña en texto plano a su hash SHA256
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Compara una contraseña en texto plano contra un hash ya guardado
        public static bool VerifyPassword(string password, string storedHash)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
