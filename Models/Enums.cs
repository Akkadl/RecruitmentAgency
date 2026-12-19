namespace RecruitmentAgency.Models;

// Пол человека.
public enum Gender
{
    Male,
    Female,
}
// Уровень образования. Порядок значений важен: каждый следующий уровень выше предыдущего,
// поэтому уровни можно сравнивать операторами >= и <=.
public enum Education
{
    Secondary,
    SecondaryVocational,
    Higher,
}
// Статус кандидата: основной (Active), устроенный (Hired), удалённый (Deleted).
public enum CandidateStatus
{
    Active,
    Hired,
    Deleted,
}
// Роль пользователя системы: администратор или сотрудник.
public enum UserRole
{
    Admin,
    Employee,
}
