namespace RecruitmentAgency.Models;

public class Placement : Entity
{
    public int CandidateId { get; private set; } // ID принятого кандидата
    public int VacancyId { get; private set; } // ID вакансии, на которую приняли
    public DateTime HireDate { get; private set; } // дата приёма
    public decimal Fee { get; private set; } // гонорар агентству
    public bool IsFeePaid { get; private set; } // оплатил ли работодатель гонорар
    public DateTime? FireDate { get; private set; } // дата увольнения, null, пока не уволен

    public Placement(int candidateId, int vacancyId, DateTime hireDate, decimal fee)
    {
        if (candidateId <= 0)
        {
            throw new ArgumentException("ID кандидата не указан");
        }
        if (vacancyId <= 0)
        {
            throw new ArgumentException("ID вакансии не указан");
        }
        if (fee <= 0)
        {
            throw new ArgumentException("Гонорар должен быть больше нуля");
        }
        if (hireDate.Date > DateTime.Today)
        {
            throw new ArgumentException("Дата приёма не может быть в будущем");
        }

        CandidateId = candidateId;
        VacancyId = vacancyId;
        HireDate = hireDate;
        Fee = fee;
    }

    public void MarkFeePaid()
    {
        if (IsFeePaid)
        {
            throw new InvalidOperationException("Работодатель уже оплатил гонорар");
        }
        IsFeePaid = true;
    }

    public void Dismiss(DateTime fireDate)
    {
        if (FireDate != null)
        {
            throw new InvalidOperationException("Сотрудник уже уволен");
        }
        if (fireDate.Date < HireDate.Date)
        {
            throw new ArgumentException("Дата увольнения не может быть раньше даты приёма");
        }
        FireDate = fireDate;
    }

    public bool NeedsReplacement()
    {
        return FireDate.HasValue && FireDate.Value <= HireDate.AddMonths(3); // положена ли замена (если кандидата уволили в течение 3 месяцев после приёма, агентство бесплатно даёт замену)
    }
}