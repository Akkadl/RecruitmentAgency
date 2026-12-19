using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

// Регистрация пользователей и вход в систему.
public class AuthService
{
    private readonly DataStore _store;

    public AuthService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    // Есть ли в системе хотя бы один пользователь (нужно для первого запуска).
    public bool HasUsers()
    {
        return _store.Users.Count > 0;
    }

    // Регистрирует пользователя: проверяет логин и пароль, исключает дубликаты логина,
    // сохраняет только соль и хеш пароля.
    public User Register(string login, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Укажите логин");
        }
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            throw new ArgumentException("Пароль должен содержать не менее 6 символов");
        }

        string cleanLogin = login.Trim();
        if (_store.Users.Any(u => string.Equals(u.Login, cleanLogin, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Пользователь с таким логином уже существует");
        }

        string salt = PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.Hash(password, salt);

        User user = new User(cleanLogin, hash, salt, role);
        _store.AddUser(user);
        return user;
    }

    // Выполняет вход. При любой ошибке возвращает null и не сообщает, что именно неверно
    // (логин или пароль), чтобы нельзя было подбирать логины.
    public User? Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        string cleanLogin = login.Trim();
        User? user = _store.Users.FirstOrDefault(u =>
            string.Equals(u.Login, cleanLogin, StringComparison.OrdinalIgnoreCase));

        if (user == null)
        {
            return null;
        }

        return PasswordHasher.Verify(password, user.Salt, user.PasswordHash) ? user : null;
    }
}
