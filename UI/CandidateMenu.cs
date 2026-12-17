using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

public class CandidateMenu
{
    private readonly DataStore _store;
    private readonly RegistrationService _registration;
    private readonly MatchingService _matching;
    private readonly DocumentService _documents;
    private readonly User _user;

    public CandidateMenu(DataStore store, RegistrationService registration, MatchingService matching,
        DocumentService documents, User user)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _registration = registration ?? throw new ArgumentNullException(nameof(registration));
        _matching = matching ?? throw new ArgumentNullException(nameof(matching));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
        _user = user ?? throw new ArgumentNullException(nameof(user));
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Кандидаты ===");
            Console.WriteLine("1. Добавить кандидата");
            Console.WriteLine("2. Список кандидатов");
            Console.WriteLine("3. Поиск кандидатов");
            Console.WriteLine("4. Подать заявку и выдать квитанцию");
            Console.WriteLine("5. Резюме кандидата");
            Console.WriteLine("6. Удалить кандидата (только администратор)");
            Console.WriteLine("0. Назад");

            int choice = ConsoleHelper.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1:
                    ConsoleHelper.Run(AddCandidate);
                    break;
                case 2:
                    ListCandidates();
                    break;
                case 3:
                    SearchCandidates();
                    break;
                case 4:
                    ConsoleHelper.Run(RegisterRequest);
                    break;
                case 5:
                    ConsoleHelper.Run(ShowResume);
                    break;
                case 6:
                    ConsoleHelper.Run(DeleteCandidate);
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Нет такого пункта.");
                    break;
            }
        }
    }

    private void AddCandidate()
    {
        string lastName = ConsoleHelper.ReadString("Фамилия: ");
        string firstName = ConsoleHelper.ReadString("Имя: ");
        string middleName = ConsoleHelper.ReadString("Отчество: ");
        string address = ConsoleHelper.ReadString("Адрес: ");
        string phone = ConsoleHelper.ReadString("Телефон: ");
        string email = ConsoleHelper.ReadString("E-mail: ");
        Gender gender = ConsoleHelper.ReadGender();
        DateTime birthDate = ConsoleHelper.ReadDate("Дата рождения (дд.мм.гггг): ");
        Education education = ConsoleHelper.ReadEducation();
        string position = ConsoleHelper.ReadString("Желаемая профессия: ");
        int experience = ConsoleHelper.ReadInt("Стаж (лет): ");
        decimal minSalary = ConsoleHelper.ReadDecimal("Минимальная зарплата: ");
        string district = ConsoleHelper.ReadString("Желаемый район: ");

        Candidate candidate = new Candidate(lastName, firstName, middleName, address, phone, email,
            gender, birthDate, education, position, experience, minSalary, district);
        _store.AddCandidate(candidate);
        Console.WriteLine($"Кандидат добавлен, ID: {candidate.Id}");
    }

    private void ListCandidates()
    {
        PrintCandidates(_store.Candidates
            .Where(c => c.Status != CandidateStatus.Deleted)
            .OrderBy(c => c.LastName));
    }

    private void SearchCandidates()
    {
        string position = ConsoleHelper.ReadString("Профессия (Enter - любая): ");
        Education? education = ConsoleHelper.ReadOptionalEducation();
        decimal? maxSalary = ConsoleHelper.ReadOptionalDecimal("Максимальная зарплата (Enter - любая): ");

        PrintCandidates(_matching.SearchCandidates(position, education, maxSalary));
    }

    private void RegisterRequest()
    {
        Candidate? candidate = ChooseCandidate();
        if (candidate == null)
        {
            return;
        }

        decimal amount = ConsoleHelper.ReadDecimal("Сумма регистрационного взноса: ");
        DateTime date = ConsoleHelper.ReadDateOrToday("Дата оплаты (дд.мм.гггг, Enter - сегодня): ");

        Receipt receipt = _registration.RegisterJobRequest(candidate, amount, date);
        string text = _documents.BuildReceipt(receipt);

        Console.WriteLine();
        Console.WriteLine(text);

        if (ConsoleHelper.Confirm("Сохранить квитанцию в файл?"))
        {
            string path = _documents.SaveToFile($"Квитанция {receipt.Number}.txt", text);
            Console.WriteLine($"Сохранено: {path}");
        }
    }

    private void ShowResume()
    {
        Candidate? candidate = ChooseCandidate();
        if (candidate == null)
        {
            return;
        }

        string text = _documents.BuildResume(candidate);
        Console.WriteLine();
        Console.WriteLine(text);

        if (ConsoleHelper.Confirm("Сохранить резюме в файл?"))
        {
            string path = _documents.SaveToFile($"Резюме {candidate.LastName} {candidate.Id}.txt", text);
            Console.WriteLine($"Сохранено: {path}");
        }
    }

    private void DeleteCandidate()
    {
        if (_user.Role != UserRole.Admin)
        {
            Console.WriteLine("Недостаточно прав: удалять может только администратор.");
            return;
        }

        Candidate? candidate = ChooseCandidate();
        if (candidate == null)
        {
            return;
        }

        if (ConsoleHelper.Confirm($"Удалить кандидата {candidate.LastName} {candidate.FirstName}?"))
        {
            candidate.MarkDeleted();
            Console.WriteLine("Кандидат удалён (статус «удалённый»).");
        }
    }

    private Candidate? ChooseCandidate()
    {
        List<Candidate> available = _store.Candidates
            .Where(c => c.Status != CandidateStatus.Deleted)
            .ToList();

        if (available.Count == 0)
        {
            Console.WriteLine("Кандидатов нет.");
            return null;
        }

        PrintCandidates(available);
        int id = ConsoleHelper.ReadInt("ID кандидата: ");
        Candidate? candidate = available.FirstOrDefault(c => c.Id == id);
        if (candidate == null)
        {
            Console.WriteLine("Кандидат не найден.");
        }
        return candidate;
    }

    private static void PrintCandidates(IEnumerable<Candidate> candidates)
    {
        List<Candidate> list = candidates.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }

        foreach (Candidate c in list)
        {
            Console.WriteLine($"{c.Id}. {FullName(c)}, {c.Age} лет, " +
                              $"{c.DesiredPosition}, район: {c.DesiredDistrict}, " +
                              $"от {c.MinSalary:N0} руб., статус: {StatusText(c.Status)}");
        }
    }

    private static string FullName(Candidate c)
    {
        return $"{c.LastName} {c.FirstName} {c.MiddleName}".Trim();
    }

    private static string StatusText(CandidateStatus status)
    {
        return status switch
        {
            CandidateStatus.Active => "основной",
            CandidateStatus.Hired => "устроенный",
            CandidateStatus.Deleted => "удалённый",
            _ => status.ToString()
        };
    }
}
