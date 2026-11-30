using System;
using System.Security.Cryptography;

namespace CMS_Admin.BAL.Helpers
{
    public static class PasswordSecurity
    {
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 32;  // 256 bit
        private const int Iterations = 100000;
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA256;

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithm,
                KeySize
            );

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(hashedPassword))
            {
                return false;
            }

            if (hashedPassword.Contains('.'))
            {
                var parts = hashedPassword.Split('.', 2);
                if (parts.Length != 2) return false;

                try
                {
                    byte[] salt = Convert.FromBase64String(parts[0]);
                    byte[] hash = Convert.FromBase64String(parts[1]);

                    byte[] testHash = Rfc2898DeriveBytes.Pbkdf2(
                        password,
                        salt,
                        Iterations,
                        HashAlgorithm,
                        KeySize
                    );

                    return CryptographicOperations.FixedTimeEquals(hash, testHash);
                }
                catch
                {
                    return false;
                }
            }

            // Fallback check for plain SHA hashes
            try
            {
                using var sha256 = SHA256.Create();
                var pBytes = System.Text.Encoding.UTF8.GetBytes(password);
                var h256 = Convert.ToBase64String(sha256.ComputeHash(pBytes));
                if (string.Equals(h256, hashedPassword, StringComparison.Ordinal)) return true;

                using var sha512 = SHA512.Create();
                var h512 = Convert.ToBase64String(sha512.ComputeHash(pBytes));
                if (string.Equals(h512, hashedPassword, StringComparison.Ordinal)) return true;
            }
            catch { }

            return false;
        }
    }
}

