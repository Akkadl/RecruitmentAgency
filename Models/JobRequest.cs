namespace RecruitmentAgency.Models;
// заявка кандидата на поиск работы. Один кандидат может подать несколько заявок, и каждая оплачивается отдельно (квитанцией).
public class JobRequest : Entity
{
    public int CandidateId { get; private set; }
    public DateTime Date { get; private set; }
    
    public JobRequest (int candidateId, DateTime date)
    {
        if (candidateId <= 0)
        {
            throw new ArgumentException("Укажите кандидата");
        }
        if (date.Date > DateTime.Today) // не может быть больше текущей даты, date.DAte  сравнивает только даты 
        {
            throw new ArgumentException("Дата не может быть в будущем");
        }
        CandidateId = candidateId;
        Date = date;
    }

}