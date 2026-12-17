using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

public class MainMenu
{
    private readonly DataStore _store;
    private readonly AuthService _auth;
    private readonly RegistrationService _registration;
    private readonly MatchingService _matching;
    private readonly PlacementService _placements;
    private readonly DocumentService _documents;

    public MainMenu(DataStore store, AuthService auth, RegistrationService registration,
        MatchingService matching, PlacementService placements, DocumentService documents)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        _registration = registration ?? throw new ArgumentNullException(nameof(registration));
        _matching = matching ?? throw new ArgumentNullException(nameof(matching));
        _placements = placements ?? throw new ArgumentNullException(nameof(placements));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
    }

    public void Run()
    {
        Console.WriteLine("=== Информационная система кадрового агентства ===");

        User? user = Authenticate();
        if (user == null)
        {
            return;
        }

        EmployerMenu employerMenu = new EmployerMenu(_store, _registration);
        CandidateMenu candidateMenu = new CandidateMenu(_store, _registration, _matching, _documents, user);
        PlacementMenu placementMenu = new PlacementMenu(_store, _matching, _placements, _documents);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Главное меню (пользователь: {user.Login}) ===");
            Console.WriteLine("1. Работодатели");
            Console.WriteLine("2. Кандидаты");
            Console.WriteLine("3. Подбор и трудоустройство");
            if (user.Role == UserRole.Admin)
            {
                Console.WriteLine("4. Добавить пользователя");
            }
            Console.WriteLine("0. Выход");

            int choice = ConsoleHelper.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1:
                    employerMenu.Show();
                    break;
                case 2:
                    candidateMenu.Show();
                    break;
                case 3:
                    placementMenu.Show();
                    break;
                case 4 when user.Role == UserRole.Admin:
                    ConsoleHelper.Run(AddUser);
                    break;
                case 0:
                    _store.Save();
                    Console.WriteLine("Данные сохранены. До свидания!");
                    return;
                default:
                    Console.WriteLine("Нет такого пункта.");
                    break;
            }

            _store.Save();
        }
    }

    private User? Authenticate()
    {
        if (!_auth.HasUsers())
        {
            Console.WriteLine("Первый запуск: создайте учётную запись администратора.");
            while (true)
            {
                try
                {
                    string newLogin = ConsoleHelper.ReadString("Логин: ");
                    string newPassword = ConsoleHelper.ReadPassword("Пароль (не менее 6 символов): ");
                    _auth.Register(newLogin, newPassword, UserRole.Admin);
                    _store.Save();
                    Console.WriteLine("Администратор создан.");
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            string login = ConsoleHelper.ReadString("Логин: ");
            string password = ConsoleHelper.ReadPassword("Пароль: ");

            User? user = _auth.Login(login, password);
            if (user != null)
            {
                return user;
            }
            Console.WriteLine($"Неверный логин или пароль (попытка {attempt} из 3).");
        }

        Console.WriteLine("Слишком много неудачных попыток. Программа завершена.");
        return null;
    }

    private void AddUser()
    {
        string login = ConsoleHelper.ReadString("Логин нового пользователя: ");
        string password = ConsoleHelper.ReadPassword("Пароль (не менее 6 символов): ");
        int roleChoice = ConsoleHelper.ReadInt("Роль (1 - администратор, 2 - сотрудник): ");
        UserRole role = roleChoice == 1 ? UserRole.Admin : UserRole.Employee;

        _auth.Register(login, password, role);
        Console.WriteLine("Пользователь добавлен.");
    }
}
