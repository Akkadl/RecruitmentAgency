namespace RecruitmentAgency.Models;

// Квитанция (приходный ордер) об оплате заявки. Номер имеет вид "порядковый номер/год".
public class Receipt : Entity
{
    public string Number { get; private set; }
    public int JobRequestId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }

    // Создаёт квитанцию: номер не пустой, заявка указана, сумма больше нуля, дата не в будущем.
    public Receipt(string number, int jobRequestId, decimal amount, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Номер квитанции не указан");
        }
        if (jobRequestId <= 0)
        {
            throw new ArgumentException("ID заявки не указан");
        }
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма взноса должна быть больше нуля");
        }
        if (date.Date > DateTime.Today)
        {
            throw new ArgumentException("Дата не может быть в будущем");
        }

        Number = number;
        JobRequestId = jobRequestId;
        Amount = amount;
        Date = date;
    }
}
