using System.Security.Cryptography;

namespace KochetovStreaming.Services
{
    public class PasswordHasher
    {
        private const int SaltSize = 16, HashSize = 32, Iterations = 100_000;
        public static string Hash(string password)
        {
            var Salt = RandomNumberGenerator.GetBytes(SaltSize);
            var Hash = Rfc2898DeriveBytes.Pbkdf2(password, Salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Iterations}.{Convert.ToBase64String(Salt)}.{Convert.ToBase64String(Hash)}";
        }

        public static bool Verify(string password, string stored)
        {
            var Parts = stored.Split('.');
            if (Parts.Length != 3 ) return false ;
            var iterations = int.Parse(Parts[0]);
            var salt = Convert.FromBase64String(Parts[1]);
            var expected = Convert.FromBase64String(Parts[2]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
