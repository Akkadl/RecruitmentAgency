namespace RecruitmentAgency.Models;

// Вакансия работодателя: профессия, зарплата и ограничения на кандидата.
public class Vacancy : Entity
{
    // Номер договора, в рамках которого размещена вакансия.
    public int ContractId { get; private set; }
    public string Position { get; private set; }
    public int PlacesCount { get; private set; }
    public decimal Salary { get; private set; }
    public string District { get; private set; }
    // Требуемый пол. Значение null означает, что пол не имеет значения.
    public Gender? RequiredGender { get; private set; }
    public int MinAge { get; private set; }
    public int MaxAge { get; private set; }
    public Education MinEducation { get; private set; }
    public int MinExperience { get; private set; }
    // Признак закрытой вакансии (на неё уже принят сотрудник).
    public bool IsClosed { get; private set; }

    // Создаёт вакансию, предварительно проверяя все ограничения.
    public Vacancy(int contractId, string position, int placesCount, decimal salary, string district,
        Gender? requiredGender, int minAge, int maxAge, Education minEducation, int minExperience)
    {
        if (contractId <= 0)
        {
            throw new ArgumentException("ID договора должен быть больше нуля");
        }
        if (string.IsNullOrWhiteSpace(position))
        {
            throw new ArgumentException("Профессия на котору ищут не задана");
        }
        if (placesCount <= 0)
        {
            throw new ArgumentException("Количество мест должно быть больше нуля");
        }
        if (salary <= 0)
        {
            throw new ArgumentException("Зарплата должна быть больше нуля");
        }
        if (minAge < 1 || minAge > maxAge)
        {
            throw new ArgumentException("Минимальный возраст должен быть не меньше 1 и не больше максимального");
        }

        ContractId = contractId;
        Position = position;
        PlacesCount = placesCount;
        Salary = salary;
        District = district;
        RequiredGender = requiredGender;
        MinAge = minAge;
        MaxAge = maxAge;
        MinEducation = minEducation;
        MinExperience = minExperience;
    }

    // Закрывает вакансию. Повторное закрытие - ошибка.
    public void Close()
    {
        if (IsClosed)
        {
            throw new InvalidOperationException("Вакансия уже закрыта");
        }
        IsClosed = true;
    }
}
