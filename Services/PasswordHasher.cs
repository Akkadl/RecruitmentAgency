using System.Security.Cryptography;

namespace RecruitmentAgency.Services;

public static class PasswordHasher
{
    private const int SaltSize = 16;      // длина соли в байтах
    private const int HashSize = 32;      // длина хеша в байтах
    private const int Iterations = 600000; // сколько раз повторяется хеширование

    public static string GenerateSalt()
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return Convert.ToBase64String(salt);
    }

    public static string Hash(string password, string salt)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Пароль не может быть пустым");
        }

        byte[] saltBytes = Convert.FromBase64String(salt);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);
        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string password, string salt, string hash)
    {
        byte[] actual = Convert.FromBase64String(Hash(password, salt));
        byte[] expected = Convert.FromBase64String(hash);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}