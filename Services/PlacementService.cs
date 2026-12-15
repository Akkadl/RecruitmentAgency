using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

public class PlacementService
{
    private readonly DataStore _store;

    public PlacementService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Placement Hire(Candidate candidate, Vacancy vacancy, decimal fee, DateTime hireDate)
    {
        if (candidate == null)
        {
            throw new ArgumentNullException(nameof(candidate));
        }
        if (vacancy == null)
        {
            throw new ArgumentNullException(nameof(vacancy));
        }
        if (candidate.Status != CandidateStatus.Active)
        {
            throw new InvalidOperationException("Нанять можно только активного кандидата");
        }
        if (vacancy.IsClosed)
        {
            throw new InvalidOperationException("Вакансия уже закрыта");
        }

        Placement placement = new Placement(candidate.Id, vacancy.Id, hireDate, fee);

        candidate.MarkHired();
        vacancy.Close();
        _store.AddPlacement(placement);

        return placement;
    }

    public void RegisterFee(Placement placement)
    {
        if (placement == null)
        {
            throw new ArgumentNullException(nameof(placement));
        }
        placement.MarkFeePaid();
    }

    public bool Dismiss(Placement placement, DateTime fireDate)
    {
        if (placement == null)
        {
            throw new ArgumentNullException(nameof(placement));
        }
        placement.Dismiss(fireDate);
        return placement.NeedsReplacement();
    }

    public Vacancy CreateReplacementVacancy(Placement placement)
    {
        if (placement == null)
        {
            throw new ArgumentNullException(nameof(placement));
        }
        if (!placement.NeedsReplacement())
        {
            throw new InvalidOperationException("Бесплатная замена не положена");
        }

        Vacancy old = _store.Vacancies.FirstOrDefault(v => v.Id == placement.VacancyId)
            ?? throw new InvalidOperationException("Исходная вакансия не найдена");

        Vacancy replacement = new Vacancy(old.ContractId, old.Position, 1, old.Salary, old.District,
            old.RequiredGender, old.MinAge, old.MaxAge, old.MinEducation, old.MinExperience);

        _store.AddVacancy(replacement);
        return replacement;
    }
}