using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

public class EmployerMenu
{
    private readonly DataStore _store;
    private readonly RegistrationService _registration;

    public EmployerMenu(DataStore store, RegistrationService registration)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _registration = registration ?? throw new ArgumentNullException(nameof(registration));
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Работодатели ===");
            Console.WriteLine("1. Добавить работодателя");
            Console.WriteLine("2. Список работодателей");
            Console.WriteLine("3. Заключить договор");
            Console.WriteLine("4. Список договоров");
            Console.WriteLine("5. Добавить вакансию");
            Console.WriteLine("6. Список вакансий");
            Console.WriteLine("0. Назад");

            int choice = ConsoleHelper.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1:
                    ConsoleHelper.Run(AddEmployer);
                    break;
                case 2:
                    ListEmployers();
                    break;
                case 3:
                    ConsoleHelper.Run(SignContract);
                    break;
                case 4:
                    ListContracts();
                    break;
                case 5:
                    ConsoleHelper.Run(AddVacancy);
                    break;
                case 6:
                    ListVacancies();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Нет такого пункта.");
                    break;
            }
        }
    }

    private void AddEmployer()
    {
        string name = ConsoleHelper.ReadString("Название: ");
        string legalForm = ConsoleHelper.ReadString("Организационно-правовая форма (например, ООО): ");
        string ownershipForm = ConsoleHelper.ReadString("Форма собственности (государственная, частная...): ");
        string address = ConsoleHelper.ReadString("Адрес: ");
        string phone = ConsoleHelper.ReadString("Телефон отдела кадров: ");
        string email = ConsoleHelper.ReadString("E-mail: ");
        string inspector = ConsoleHelper.ReadString("ФИО инспектора по кадрам: ");

        Employer employer = new Employer(name, legalForm, ownershipForm, address, phone, email, inspector);
        _store.AddEmployer(employer);
        Console.WriteLine($"Работодатель добавлен, ID: {employer.Id}");
    }

    private void ListEmployers()
    {
        if (_store.Employers.Count == 0)
        {
            Console.WriteLine("Работодателей нет.");
            return;
        }

        foreach (Employer e in _store.Employers.OrderBy(e => e.Name))
        {
            Console.WriteLine($"{e.Id}. {e.Name} ({e.LegalForm}), {e.Address}, тел. {e.Phone}");
        }
    }

    private Employer? ChooseEmployer()
    {
        if (_store.Employers.Count == 0)
        {
            Console.WriteLine("Сначала добавьте работодателя.");
            return null;
        }

        ListEmployers();
        int id = ConsoleHelper.ReadInt("ID работодателя: ");
        Employer? employer = _store.Employers.FirstOrDefault(e => e.Id == id);
        if (employer == null)
        {
            Console.WriteLine("Работодатель не найден.");
        }
        return employer;
    }

    private void SignContract()
    {
        Employer? employer = ChooseEmployer();
        if (employer == null)
        {
            return;
        }

        DateTime date = ConsoleHelper.ReadDateOrToday("Дата договора (дд.мм.гггг, Enter - сегодня): ");
        Contract contract = _registration.SignContract(employer, date);
        Console.WriteLine($"Договор № {contract.Number} заключён с «{employer.Name}»");
    }

    private void ListContracts()
    {
        var rows = (from c in _store.Contracts
                    join e in _store.Employers on c.EmployerId equals e.Id
                    orderby c.Date
                    select new { c.Id, c.Number, c.Date, Employer = e.Name }).ToList();

        if (rows.Count == 0)
        {
            Console.WriteLine("Договоров нет.");
            return;
        }

        foreach (var row in rows)
        {
            Console.WriteLine($"{row.Id}. № {row.Number} от {row.Date:dd.MM.yyyy}, {row.Employer}");
        }
    }

    private void AddVacancy()
    {
        if (_store.Contracts.Count == 0)
        {
            Console.WriteLine("Сначала заключите договор.");
            return;
        }

        ListContracts();
        int contractId = ConsoleHelper.ReadInt("ID договора: ");
        if (!_store.Contracts.Any(c => c.Id == contractId))
        {
            Console.WriteLine("Договор не найден.");
            return;
        }

        string position = ConsoleHelper.ReadString("Профессия (должность): ");
        int places = ConsoleHelper.ReadInt("Количество рабочих мест: ");
        decimal salary = ConsoleHelper.ReadDecimal("Зарплата: ");
        string district = ConsoleHelper.ReadString("Район города: ");
        Gender? gender = ConsoleHelper.ReadOptionalGender();
        int minAge = ConsoleHelper.ReadInt("Минимальный возраст: ");
        int maxAge = ConsoleHelper.ReadInt("Максимальный возраст: ");
        Education education = ConsoleHelper.ReadEducation();
        int experience = ConsoleHelper.ReadInt("Минимальный стаж (лет): ");

        Vacancy vacancy = new Vacancy(contractId, position, places, salary, district,
            gender, minAge, maxAge, education, experience);
        _store.AddVacancy(vacancy);
        Console.WriteLine($"Вакансия добавлена, ID: {vacancy.Id}");
    }

    private void ListVacancies()
    {
        var rows = (from v in _store.Vacancies
                    join c in _store.Contracts on v.ContractId equals c.Id
                    join e in _store.Employers on c.EmployerId equals e.Id
                    orderby e.Name, v.Position
                    select new { v.Id, v.Position, v.PlacesCount, v.Salary, v.District, v.IsClosed, Employer = e.Name }).ToList();

        if (rows.Count == 0)
        {
            Console.WriteLine("Вакансий нет.");
            return;
        }

        foreach (var row in rows)
        {
            string status = row.IsClosed ? "закрыта" : "открыта";
            Console.WriteLine($"{row.Id}. {row.Position} ({row.Employer}), мест: {row.PlacesCount}, " +
                              $"{row.Salary:N0} руб., район: {row.District}, {status}");
        }
    }
}