using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

// Подбор кандидатов: автоматический по вакансии и поиск с необязательными фильтрами.
public class MatchingService
{
    private readonly DataStore _store;

    public MatchingService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    // Автоподбор: возвращает основных кандидатов, подходящих под вакансию.
    // Каждый Where добавляет одно условие, кандидат должен удовлетворять всем.
    public List<Candidate> FindForVacancy(Vacancy vacancy)
    {
        if (vacancy == null)
        {
            throw new ArgumentNullException(nameof(vacancy));
        }
        if (vacancy.IsClosed)
        {
            return new List<Candidate>();
        }

        // Цепочка условий LINQ: статус, профессия, район, зарплата, образование, опыт, возраст, пол.
        return _store.Candidates
            .Where(c => c.Status == CandidateStatus.Active)
            .Where(c => string.Equals(c.DesiredPosition, vacancy.Position, StringComparison.OrdinalIgnoreCase))
            .Where(c => string.Equals(c.DesiredDistrict, vacancy.District, StringComparison.OrdinalIgnoreCase))
            .Where(c => c.MinSalary <= vacancy.Salary)
            .Where(c => c.Education >= vacancy.MinEducation)
            .Where(c => c.Experience >= vacancy.MinExperience)
            .Where(c => c.Age >= vacancy.MinAge && c.Age <= vacancy.MaxAge)
            .Where(c => vacancy.RequiredGender == null || c.Gender == vacancy.RequiredGender)
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToList();
    }

    // Поиск по необязательным фильтрам: часть названия профессии, минимальное образование,
    // предельная зарплата. Запрос строится по шагам и выполняется только в ToList().
    public List<Candidate> SearchCandidates(string? position, Education? minEducation, decimal? maxSalary)
    {
        IEnumerable<Candidate> query = _store.Candidates
            .Where(c => c.Status == CandidateStatus.Active);

        if (!string.IsNullOrWhiteSpace(position))
        {
            string text = position.Trim();
            query = query.Where(c => c.DesiredPosition.Contains(text, StringComparison.OrdinalIgnoreCase));
        }
        if (minEducation.HasValue)
        {
            query = query.Where(c => c.Education >= minEducation.Value);
        }
        if (maxSalary.HasValue)
        {
            query = query.Where(c => c.MinSalary <= maxSalary.Value);
        }

        return query.OrderBy(c => c.LastName).ToList();
    }
}
