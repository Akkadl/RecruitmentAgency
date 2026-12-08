namespace RecruitmentAgency.Models;

public enum Gender
{
    Man,
    Female,
}
public enum Education
{
    Secondary,           // Среднее
    SecondaryVocational, // Среднее специальное (можно также назвать Vocational)
    Higher               // Высшее
}
public enum CandidateStatus
{
    Active,  // Основной (ищет работу)
    Hired,   // Устроенный (принят на работу)
    Deleted  // Удалённый (убран из системы)
}
