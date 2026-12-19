namespace RecruitmentAgency.Models;

// Пользователь системы. Пароль не хранится: только хеш и соль.
public class User : Entity
{
    public string Login { get; private set; }
    public string PasswordHash { get; private set; }
    public string Salt { get; private set; }
    public UserRole Role { get; private set; }

    // Создаёт пользователя. Логин, хеш пароля и соль обязательны.
    public User(string login, string passwordHash, string salt, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Укажите логин");
        }
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Хеш пароля не указан");
        }
        if (string.IsNullOrWhiteSpace(salt))
        {
            throw new ArgumentException("Соль не указана");
        }
        Login = login;
        PasswordHash = passwordHash;
        Salt = salt;
        Role = role;
    }
}
