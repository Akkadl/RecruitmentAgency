namespace RecruitmentAgency.Models;

// Приём кандидата на работу по вакансии. Хранит гонорар агентства и дату увольнения.
public class Placement : Entity
{
    public int CandidateId { get; private set; }
    public int VacancyId { get; private set; }
    public DateTime HireDate { get; private set; }
    public decimal Fee { get; private set; }
    // Оплатил ли работодатель гонорар агентству.
    public bool IsFeePaid { get; private set; }
    // Дата увольнения. Значение null означает, что сотрудник работает.
    public DateTime? FireDate { get; private set; }

    // Создаёт запись о приёме. Гонорар должен быть больше нуля, дата не в будущем.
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

    // Фиксирует оплату гонорара. Повторная оплата - ошибка.
    public void MarkFeePaid()
    {
        if (IsFeePaid)
        {
            throw new InvalidOperationException("Работодатель уже оплатил гонорар");
        }
        IsFeePaid = true;
    }

    // Фиксирует увольнение сотрудника. Дата увольнения не может быть раньше даты приёма.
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

    // Положена ли бесплатная замена: сотрудник уволен не позже чем через 3 месяца после приёма.
    public bool NeedsReplacement()
    {
        return FireDate.HasValue && FireDate.Value <= HireDate.AddMonths(3);
    }
}
