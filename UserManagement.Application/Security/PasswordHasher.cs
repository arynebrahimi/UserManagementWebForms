
using System;
using System.Security.Cryptography;
using System.Text;

namespace UserManagement.Application.Security
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public static string Hash(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                passwordBytes,
                salt,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                return $"PBKDF2-SHA256${Iterations}$" +
                       $"{Convert.ToBase64String(salt)}$" +
                       $"{Convert.ToBase64String(hash)}";
            }
        }

        public static bool Verify(
            string password,
            string storedHash)
        {
            if (password == null || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split('$');

            if (parts.Length != 4 ||
                parts[0] != "PBKDF2-SHA256")
                return false;

            if (!int.TryParse(parts[1], out int iterations) ||
                iterations < 100000 ||
                iterations > 1000000)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    expectedHash.Length != HashSize)
                    return false;

                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    passwordBytes,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    byte[] actualHash = pbkdf2.GetBytes(HashSize);

                    return FixedTimeEquals(actualHash, expectedHash);
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < a.Length; i++)
                difference |= a[i] ^ b[i];

            return difference == 0;
        }
    }
}
