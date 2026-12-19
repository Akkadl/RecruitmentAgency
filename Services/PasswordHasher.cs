using System.Security.Cryptography;

namespace RecruitmentAgency.Services;

// Безопасное хранение паролей: алгоритм PBKDF2 со случайной солью.
public static class PasswordHasher
{
    // Параметры: длина соли и хеша (байт) и число итераций (замедляет перебор паролей).
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600000;

    // Генерирует случайную соль криптографически стойким генератором.
    public static string GenerateSalt()
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return Convert.ToBase64String(salt);
    }

    // Вычисляет хеш пароля с заданной солью. Результат - строка Base64.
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

    // Проверяет пароль: сравнивает хеши за постоянное время (защита от атаки по времени ответа).
    public static bool Verify(string password, string salt, string hash)
    {
        byte[] actual = Convert.FromBase64String(Hash(password, salt));
        byte[] expected = Convert.FromBase64String(hash);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
