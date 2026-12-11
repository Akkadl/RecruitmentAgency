namespace RecruitmentAgency.Models;

public class Receipt : Entity // квитанция об оплате регистрации одной заявки
{
    public string Number { get; private set; } // номер вида 12/2026
    public int JobRequestId { get; private set; } // ID оплачиваемой заявки
    public decimal Amount { get; private set; } // сумма взноса
    public DateTime Date { get; private set; } // дата оплаты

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