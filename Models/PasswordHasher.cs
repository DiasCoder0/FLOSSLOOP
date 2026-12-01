using System;
using System.Security.Cryptography;

namespace FLOSSLOOP.Models
{
    /// <summary>
    /// Hash password dengan PBKDF2-SHA256 (bawaan .NET).
    /// Format tersimpan: pbkdf2$iterasi$salt$hash
    /// </summary>
    public static class PasswordHasher
    {
        private const string Awalan = "pbkdf2$";
        private const int Iterasi = 600_000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterasi, HashAlgorithmName.SHA256, 32);
            return Awalan + Iterasi + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool SudahHash(string tersimpan)
        {
            return tersimpan.StartsWith(Awalan, StringComparison.Ordinal);
        }

        public static bool Cocok(string password, string tersimpan)
        {
            string[] bagian = tersimpan.Split('$');
            if (!SudahHash(tersimpan) || bagian.Length != 4 ||
                !int.TryParse(bagian[1], out int iterasi) || iterasi <= 0)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(bagian[2]);
                byte[] benar = Convert.FromBase64String(bagian[3]);
                if (benar.Length == 0)
                    return false;

                byte[] coba = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterasi, HashAlgorithmName.SHA256, benar.Length);
                return CryptographicOperations.FixedTimeEquals(coba, benar);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
