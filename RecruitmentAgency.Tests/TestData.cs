using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Tests;

// Вспомогательные методы: создают готовые объекты, чтобы тесты были короткими.
internal static class TestData
{
    public static DataStore NewStore()
    {
        // Путь к файлу нужен конструктору, но Save() в тестах не вызывается
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        return new DataStore(path);
    }

    public static Candidate NewCandidate(
        string lastName = "Иванов",
        string position = "Бухгалтер",
        string district = "Центральный",
        Education education = Education.Higher,
        int experience = 5,
        decimal minSalary = 40000,
        Gender gender = Gender.Male,
        DateTime? birthDate = null)
    {
        return new Candidate(lastName, "Иван", "Иванович", "ул. Ленина, 1", "123456", "a@b.ru",
            gender, birthDate ?? new DateTime(1990, 5, 20), education, position, experience,
            minSalary, district);
    }

    public static Vacancy NewVacancy(
        string position = "Бухгалтер",
        string district = "Центральный",
        decimal salary = 50000,
        Gender? requiredGender = null,
        int minAge = 20,
        int maxAge = 50,
        Education minEducation = Education.SecondaryVocational,
        int minExperience = 2)
    {
        return new Vacancy(1, position, 1, salary, district, requiredGender,
            minAge, maxAge, minEducation, minExperience);
    }
}
