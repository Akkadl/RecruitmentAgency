namespace RecruitmentAgency.Models;

public class Vacancy : Entity
{
    public int ContractId { get; private set; } // Номер договора, по которому создана вакансия. Это ссылка на Contract через Id
    public string Position { get; private set; } // Профессия или должность, кого ищут
    public int PlacesCount { get; private set; } // Сколько человек нужно взять на эту должность
    public decimal Salary { get; private set; } // Предлагаемая зарплата
    public string District { get; private set; } // Район города, где находится рабочее место
    public Gender? RequiredGender { get; private set; } // Если работодатель хочет только мужчин или только женщин. Если пол не важен, будет null
    public int MinAge { get; private set; } // Минимальный возраст кандидата
    public int MaxAge { get; private set; } // Максимальный возраст кандидата
    public Education MinEducation { get; private set; } // Образование не ниже указанного
    public int MinExperience { get; private set; } // Минимальный стаж в годах
    public bool IsClosed { get; private set; } // Закрыта ли вакансия (кандидата уже приняли). У новой всегда false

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

    public void Close()
    {
        if (IsClosed)
        {
            throw new InvalidOperationException("Вакансия уже закрыта");
        }
        IsClosed = true;
    }
}