using System;
using System.Security.Cryptography;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class PasswordHelper
    {
        private const int Iterations = 600000;

        internal static bool IsManagerPin(string value)
        {
            if (value == null || value.Length != 6) return false;
            foreach (char digit in value)
                if (digit < '0' || digit > '9') return false;
            return true;
        }

        internal static string Hash(string secret)
        {
            var salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            using (var hash = new Rfc2898DeriveBytes(secret, salt, Iterations, HashAlgorithmName.SHA256))
                return "pbkdf2-sha256$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash.GetBytes(32));
        }

        internal static bool Verify(string secret, string encoded)
        {
            if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(encoded)) return false;
            string[] parts = encoded.Split('$');
            if (parts.Length != 3 || parts[0] != "pbkdf2-sha256") return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expected = Convert.FromBase64String(parts[2]);
                if (salt.Length != 16 || expected.Length != 32) return false;
                using (var hash = new Rfc2898DeriveBytes(secret, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] actual = hash.GetBytes(32);
                    int difference = 0;
                    for (int index = 0; index < expected.Length; index++)
                        difference |= expected[index] ^ actual[index];
                    return difference == 0;
                }
            }
            catch (FormatException) { return false; }
        }
    }
}
