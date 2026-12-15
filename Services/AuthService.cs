using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

public class AuthService
{
    private readonly DataStore _store;

    public AuthService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public bool HasUsers()
    {
        return _store.Users.Count > 0;
    }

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