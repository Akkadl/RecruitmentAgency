using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

public class PlacementMenu
{
    private readonly DataStore _store;
    private readonly MatchingService _matching;
    private readonly PlacementService _placements;
    private readonly DocumentService _documents;

    public PlacementMenu(DataStore store, MatchingService matching, PlacementService placements,
        DocumentService documents)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _matching = matching ?? throw new ArgumentNullException(nameof(matching));
        _placements = placements ?? throw new ArgumentNullException(nameof(placements));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Подбор и трудоустройство ===");
            Console.WriteLine("1. Подобрать кандидатов на вакансию");
            Console.WriteLine("2. Принять кандидата на работу");
            Console.WriteLine("3. Зарегистрировать оплату гонорара");
            Console.WriteLine("4. Зарегистрировать увольнение");
            Console.WriteLine("5. Список согласованных предложений");
            Console.WriteLine("0. Назад");

            int choice = ConsoleHelper.ReadInt("Выберите пункт: ");
            switch (choice)
            {
                case 1:
                    ConsoleHelper.Run(AutoMatch);
                    break;
                case 2:
                    ConsoleHelper.Run(Hire);
                    break;
                case 3:
                    ConsoleHelper.Run(RegisterFee);
                    break;
                case 4:
                    ConsoleHelper.Run(Dismiss);
                    break;
                case 5:
                    ConsoleHelper.Run(ShowAgreedList);
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Нет такого пункта.");
                    break;
            }
        }
    }

    private void AutoMatch()
    {
        Vacancy? vacancy = ChooseOpenVacancy();
        if (vacancy == null)
        {
            return;
        }

        List<Candidate> found = _matching.FindForVacancy(vacancy);
        Console.WriteLine();
        Console.WriteLine($"Подходящие кандидаты на вакансию «{vacancy.Position}»:");
        PrintCandidates(found);
    }

    private void Hire()
    {
        Vacancy? vacancy = ChooseOpenVacancy();
        if (vacancy == null)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Подходящие кандидаты:");
        PrintCandidates(_matching.FindForVacancy(vacancy));

        int candidateId = ConsoleHelper.ReadInt("ID кандидата, которого принимает работодатель: ");
        Candidate? candidate = _store.Candidates.FirstOrDefault(c => c.Id == candidateId);
        if (candidate == null)
        {
            Console.WriteLine("Кандидат не найден.");
            return;
        }

        decimal fee = ConsoleHelper.ReadDecimal("Гонорар агентству (руб.): ");
        DateTime hireDate = ConsoleHelper.ReadDateOrToday("Дата приёма (дд.мм.гггг, Enter - сегодня): ");

        Placement placement = _placements.Hire(candidate, vacancy, fee, hireDate);
        Console.WriteLine($"Кандидат принят, запись № {placement.Id}. " +
                          "Статус кандидата: устроенный, вакансия закрыта.");
    }

    private void RegisterFee()
    {
        Placement? placement = ChoosePlacement(p => !p.IsFeePaid, "Неоплаченных гонораров нет.");
        if (placement == null)
        {
            return;
        }

        _placements.RegisterFee(placement);
        Console.WriteLine("Оплата гонорара зарегистрирована.");
    }

    private void Dismiss()
    {
        Placement? placement = ChoosePlacement(p => p.FireDate == null, "Работающих сотрудников нет.");
        if (placement == null)
        {
            return;
        }

        DateTime fireDate = ConsoleHelper.ReadDateOrToday("Дата увольнения (дд.мм.гггг, Enter - сегодня): ");
        bool needsReplacement = _placements.Dismiss(placement, fireDate);

        if (!needsReplacement)
        {
            Console.WriteLine("Увольнение зарегистрировано. Замена не положена (прошло более 3 месяцев).");
            return;
        }

        Console.WriteLine("Увольнение зарегистрировано. Положена бесплатная замена (до 3 месяцев).");
        if (ConsoleHelper.Confirm("Открыть вакансию для замены?"))
        {
            Vacancy replacement = _placements.CreateReplacementVacancy(placement);
            Console.WriteLine($"Создана новая вакансия, ID: {replacement.Id}");
        }
    }

    private void ShowAgreedList()
    {
        string text = ConsoleHelper.ReadString("ID работодателя (Enter - все): ");
        Employer? employer = null;
        if (text.Length > 0)
        {
            if (!int.TryParse(text, out int id))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            employer = _store.Employers.FirstOrDefault(e => e.Id == id);
            if (employer == null)
            {
                Console.WriteLine("Работодатель не найден.");
                return;
            }
        }

        string document = _documents.BuildAgreedList(employer);
        Console.WriteLine();
        Console.WriteLine(document);

        if (ConsoleHelper.Confirm("Сохранить список в файл?"))
        {
            string path = _documents.SaveToFile("Список согласованных предложений.txt", document);
            Console.WriteLine($"Сохранено: {path}");
        }
    }

    private Vacancy? ChooseOpenVacancy()
    {
        var rows = (from v in _store.Vacancies
                    join c in _store.Contracts on v.ContractId equals c.Id
                    join e in _store.Employers on c.EmployerId equals e.Id
                    where !v.IsClosed
                    orderby e.Name, v.Position
                    select new { Vacancy = v, Employer = e.Name }).ToList();

        if (rows.Count == 0)
        {
            Console.WriteLine("Открытых вакансий нет.");
            return null;
        }

        foreach (var row in rows)
        {
            Console.WriteLine($"{row.Vacancy.Id}. {row.Vacancy.Position} ({row.Employer}), " +
                              $"{row.Vacancy.Salary:N0} руб., район: {row.Vacancy.District}");
        }

        int id = ConsoleHelper.ReadInt("ID вакансии: ");
        Vacancy? vacancy = rows.Select(r => r.Vacancy).FirstOrDefault(v => v.Id == id);
        if (vacancy == null)
        {
            Console.WriteLine("Вакансия не найдена.");
        }
        return vacancy;
    }

    private Placement? ChoosePlacement(Func<Placement, bool> filter, string emptyMessage)
    {
        var rows = (from p in _store.Placements
                    join c in _store.Candidates on p.CandidateId equals c.Id
                    join v in _store.Vacancies on p.VacancyId equals v.Id
                    where filter(p)
                    orderby p.HireDate
                    select new { Placement = p, Candidate = c, Vacancy = v }).ToList();

        if (rows.Count == 0)
        {
            Console.WriteLine(emptyMessage);
            return null;
        }

        foreach (var row in rows)
        {
            string paid = row.Placement.IsFeePaid ? "оплачен" : "не оплачен";
            Console.WriteLine($"{row.Placement.Id}. {row.Candidate.LastName} {row.Candidate.FirstName} - " +
                              $"{row.Vacancy.Position}, принят {row.Placement.HireDate:dd.MM.yyyy}, " +
                              $"гонорар {row.Placement.Fee:N0} руб. ({paid})");
        }

        int id = ConsoleHelper.ReadInt("ID записи о приёме: ");
        Placement? placement = rows.Select(r => r.Placement).FirstOrDefault(p => p.Id == id);
        if (placement == null)
        {
            Console.WriteLine("Запись не найдена.");
        }
        return placement;
    }

    private static string FullName(Candidate c)
    {
        return $"{c.LastName} {c.FirstName} {c.MiddleName}".Trim();
    }

    private static void PrintCandidates(List<Candidate> candidates)
    {
        if (candidates.Count == 0)
        {
            Console.WriteLine("Подходящих кандидатов нет.");
            return;
        }

        foreach (Candidate c in candidates)
        {
            Console.WriteLine($"{c.Id}. {FullName(c)}, {c.Age} лет, " +
                              $"стаж {c.Experience} лет, от {c.MinSalary:N0} руб.");
        }
    }
}
