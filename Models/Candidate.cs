namespace RecruitmentAgency.Models;

public class Candidate : Entity
{
    public string LastName { get; private set; } // фамилия
    public string FirstName { get; private set; } // имя
    public string MiddleName { get; private set; } // отчество
    public string Address { get; private set; } // адрес в пределах города
    public string Phone { get; private set; } // телефон
    public string Email { get; private set; } // почта
    public Gender Gender { get; private set; } // пол
    public DateTime BirthDate { get; private set; } // дата рождения (нужна для возраста)
    public Education Education { get; private set; } // образование
    public string DesiredPosition { get; private set; } // желаемая профессия
    public int Experience { get; private set; } // стаж в годах
    public decimal MinSalary { get; private set; } // минимальная зарплата, на которую согласен
    public string DesiredDistrict { get; private set; } // желаемый район работы
    public CandidateStatus Status { get; private set; } // статус кандидата
    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;

            if (BirthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
    public Candidate(string lastName, string firstName, string middleName, string address, string phone, string email,
        Gender gender, DateTime birthDate, Education education, string desiredPosition, int experience,
        decimal minSalary, string desiredDistrict)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Укажите фамилию");
        }
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Укажите имя");
        }
        if (string.IsNullOrWhiteSpace(desiredPosition))
        {
            throw new ArgumentException("Укажите желаемую профессию");
        }
        if (string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Укажите телефон или e-mail");
        }
        if (experience < 0)
        {
            throw new ArgumentException("Опыт работы указан неверно");
        }
        if (minSalary < 0)
        {
            throw new ArgumentException("Ожидания по минимальной зарплате указаны неверно");
        }
        if (birthDate > DateTime.Today)
        {
            throw new ArgumentException("Дата рождения указана неверно");
        }

        LastName = lastName;
        FirstName = firstName;
        MiddleName = middleName;
        Address = address;
        Phone = phone;
        Email = email;
        Gender = gender;
        BirthDate = birthDate;
        Education = education;
        DesiredPosition = desiredPosition;
        Experience = experience;
        MinSalary = minSalary;
        DesiredDistrict = desiredDistrict;
        Status = CandidateStatus.Active;
    }

    public void MarkHired()
    {
        if (Status != CandidateStatus.Active)
        {
            throw new InvalidOperationException("Нанять можно только активного кандидата");
        }
        Status = CandidateStatus.Hired; // Устроенный кандидат
    }

    public void MarkDeleted()
    {
        Status = CandidateStatus.Deleted;
    }
}