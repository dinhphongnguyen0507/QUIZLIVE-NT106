using System.Security.Cryptography;
using System.Text;

namespace QUIZLIVE.server.Services
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;

        public static (string Hash, string Salt) CreateHash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            byte[] input = new byte[salt.Length + passwordBytes.Length];

            Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
            Buffer.BlockCopy(passwordBytes, 0, input, salt.Length, passwordBytes.Length);

            byte[] hash = SHA256.HashData(input);

            return (
                Convert.ToHexString(hash),
                Convert.ToBase64String(salt)
            );
        }

        public static bool VerifyPassword(
            string password,
            string storedHash,
            string storedSalt)
        {
            try
            {
                byte[] salt = Convert.FromBase64String(storedSalt);
                byte[] expectedHash = Convert.FromHexString(storedHash);

                if (salt.Length != SaltSize || expectedHash.Length != 32)
                    return false;

                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] input = new byte[salt.Length + passwordBytes.Length];

                Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
                Buffer.BlockCopy(passwordBytes, 0, input, salt.Length, passwordBytes.Length);

                byte[] actualHash = SHA256.HashData(input);

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}