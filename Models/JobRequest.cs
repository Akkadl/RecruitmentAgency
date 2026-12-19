namespace RecruitmentAgency.Models;

// Заявка кандидата на поиск работы. У кандидата может быть несколько заявок,
// каждая оплачивается отдельно.
public class JobRequest : Entity
{
    public int CandidateId { get; private set; }
    public DateTime Date { get; private set; }

    // Создаёт заявку. Дата не может быть в будущем.
    public JobRequest(int candidateId, DateTime date)
    {
        if (candidateId <= 0)
        {
            throw new ArgumentException("Укажите кандидата");
        }
        if (date.Date > DateTime.Today)
        {
            throw new ArgumentException("Дата не может быть в будущем");
        }
        CandidateId = candidateId;
        Date = date;
    }
}
