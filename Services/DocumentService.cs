using System.Text;
using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

// Формирование выходных документов в виде текста и сохранение их в файлы.
public class DocumentService
{
    private readonly DataStore _store;

    public DocumentService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    // Квитанция (приходный ордер) об оплате заявки.
    public string BuildReceipt(Receipt receipt)
    {
        if (receipt == null)
        {
            throw new ArgumentNullException(nameof(receipt));
        }

        JobRequest request = _store.JobRequests.FirstOrDefault(r => r.Id == receipt.JobRequestId)
            ?? throw new InvalidOperationException("Заявка для квитанции не найдена");
        Candidate candidate = _store.Candidates.FirstOrDefault(c => c.Id == request.CandidateId)
            ?? throw new InvalidOperationException("Кандидат не найден");

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"ПРИХОДНЫЙ ОРДЕР № {receipt.Number}");
        sb.AppendLine($"Дата: {receipt.Date:dd.MM.yyyy}");
        sb.AppendLine($"Принято от: {FullName(candidate)}");
        sb.AppendLine($"Основание: регистрация заявки на поиск работы от {request.Date:dd.MM.yyyy}");
        sb.AppendLine($"Сумма: {receipt.Amount:N2} руб.");
        return sb.ToString();
    }

    // Список согласованных предложений-заявок: для одного работодателя или для всех.
    public string BuildAgreedList(Employer? employer = null)
    {
        // Запрос LINQ в синтаксисе запросов: соединяет приёмы, вакансии, договоры,
        // работодателей и кандидатов, сортирует по дате приёма.
        var rows = (from p in _store.Placements
                    join v in _store.Vacancies on p.VacancyId equals v.Id
                    join c in _store.Contracts on v.ContractId equals c.Id
                    join e in _store.Employers on c.EmployerId equals e.Id
                    join cand in _store.Candidates on p.CandidateId equals cand.Id
                    where employer == null || e.Id == employer.Id
                    orderby p.HireDate
                    select new { Placement = p, Vacancy = v, Employer = e, Candidate = cand }).ToList();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("СПИСОК СОГЛАСОВАННЫХ ПРЕДЛОЖЕНИЙ-ЗАЯВОК");
        if (employer != null)
        {
            sb.AppendLine($"Работодатель: {employer.Name}");
        }

        if (rows.Count == 0)
        {
            sb.AppendLine("Согласованных предложений нет.");
            return sb.ToString();
        }

        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            sb.AppendLine($"{i + 1}. {FullName(row.Candidate)} - {row.Vacancy.Position}, " +
                          $"{row.Employer.Name}, принят {row.Placement.HireDate:dd.MM.yyyy}, " +
                          $"зарплата {row.Vacancy.Salary:N0} руб.");
        }
        return sb.ToString();
    }

    // Резюме кандидата (для печати или отправки).
    public string BuildResume(Candidate candidate)
    {
        if (candidate == null)
        {
            throw new ArgumentNullException(nameof(candidate));
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("РЕЗЮМЕ");
        sb.AppendLine($"ФИО: {FullName(candidate)}");
        sb.AppendLine($"Дата рождения: {candidate.BirthDate:dd.MM.yyyy} (возраст {candidate.Age})");
        sb.AppendLine($"Пол: {GenderText(candidate.Gender)}");
        sb.AppendLine($"Образование: {EducationText(candidate.Education)}");
        sb.AppendLine($"Желаемая должность: {candidate.DesiredPosition}");
        sb.AppendLine($"Стаж: {candidate.Experience} лет");
        sb.AppendLine($"Минимальная зарплата: {candidate.MinSalary:N0} руб.");
        sb.AppendLine($"Желаемый район: {candidate.DesiredDistrict}");
        sb.AppendLine($"Адрес: {candidate.Address}");
        sb.AppendLine($"Телефон: {candidate.Phone}");
        sb.AppendLine($"E-mail: {candidate.Email}");
        return sb.ToString();
    }

    // Сохраняет документ в папку Documents. Недопустимые символы в имени заменяются на "-".
    public string SaveToFile(string fileName, string content)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("Укажите имя файла");
        }

        string safeName = fileName;
        foreach (char ch in Path.GetInvalidFileNameChars())
        {
            safeName = safeName.Replace(ch, '-');
        }

        string folder = Path.Combine(AppContext.BaseDirectory, "Documents");
        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, safeName);
        File.WriteAllText(path, content, Encoding.UTF8);
        return path;
    }

    // Вспомогательные методы: ФИО одной строкой, текстовые названия пола и образования.
    private static string FullName(Candidate candidate)
    {
        return $"{candidate.LastName} {candidate.FirstName} {candidate.MiddleName}".Trim();
    }

    private static string GenderText(Gender gender)
    {
        return gender == Gender.Male ? "мужской" : "женский";
    }

    private static string EducationText(Education education)
    {
        return education switch
        {
            Education.Secondary => "среднее",
            Education.SecondaryVocational => "среднее специальное",
            Education.Higher => "высшее",
            _ => education.ToString()
        };
    }
}
