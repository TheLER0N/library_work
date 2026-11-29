using System;
using System.Security.Cryptography;

namespace LibraryApp.Security
{
    public static class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;   // Base64 = 24 символа, влезает в NVARCHAR(64)
        private const int HashSize = 32;   // Base64 = 44 символа, влезает в NVARCHAR(128)

        // Возвращает хеш, соль отдаёт через out — обе строки пишутся в Users.
        public static string Hash(string password, out string salt)
        {
            var saltBytes = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(saltBytes);
            salt = Convert.ToBase64String(saltBytes);

            using (var kdf = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(kdf.GetBytes(HashSize));
        }

        public static bool Verify(string password, string hash, string salt)
        {
            if (string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt)) return false;
            using (var kdf = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256))
            {
                byte[] actual = kdf.GetBytes(HashSize);
                byte[] expected = Convert.FromBase64String(hash);
                // Сравнение за постоянное время — без раннего выхода по первому несовпавшему байту.
                int diff = actual.Length ^ expected.Length;
                for (int i = 0; i < actual.Length && i < expected.Length; i++)
                    diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
        }
    }
}