namespace RecruitmentAgency.Models;

public class User : Entity
{
    public string Login { get; private set; }
    public string PasswordHash { get; private set; }
    public string Salt { get; private set; }
    public UserRole Role { get; private set; }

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
        if (string.IsNullOrWhiteSpace(salt)) // если кто-то получит файл с данными, он не узнает пароли. Одинаковые пароли у разных людей дают разные хеши благодаря соли.
        {
            throw new ArgumentException("Соль не указана");
        }
        Login = login;
        PasswordHash = passwordHash;
        Salt = salt;
        Role = role;
    }
}