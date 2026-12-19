namespace RecruitmentAgency.Models;

// Кандидат (соискатель): данные его резюме и текущий статус.
public class Candidate : Entity
{
    // Персональные данные кандидата из резюме.
    public string LastName { get; private set; }
    public string FirstName { get; private set; }
    public string MiddleName { get; private set; }
    public string Address { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }
    public Gender Gender { get; private set; }
    public DateTime BirthDate { get; private set; }
    public Education Education { get; private set; }
    // Желаемая профессия, опыт работы (лет), минимальная зарплата и желаемый район.
    public string DesiredPosition { get; private set; }
    public int Experience { get; private set; }
    public decimal MinSalary { get; private set; }
    public string DesiredDistrict { get; private set; }
    // Статус кандидата: основной, устроенный или удалённый.
    public CandidateStatus Status { get; private set; }

    // Возраст в полных годах. Вычисляется из даты рождения и в файл не сохраняется.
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

    // Создаёт кандидата. Обязательны фамилия, имя, профессия и хотя бы один контакт.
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

    // Переводит кандидата в статус "устроенный". Возможно только для основного кандидата.
    public void MarkHired()
    {
        if (Status != CandidateStatus.Active)
        {
            throw new InvalidOperationException("Нанять можно только активного кандидата");
        }
        Status = CandidateStatus.Hired;
    }

    // Мягкое удаление: запись остаётся в системе, но получает статус "удалённый".
    public void MarkDeleted()
    {
        Status = CandidateStatus.Deleted;
    }
}
