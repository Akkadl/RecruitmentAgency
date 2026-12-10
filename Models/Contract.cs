namespace RecruitmentAgency.Models;

public class Contract : Entity
{
    public string Number { get; private set; } //Номер вида 5/2026
    public DateTime Date { get; private set; } // Дата Заключения. Встроенный тип C#
    public int EmployerId { get; private set; } // Id работодателя
     
    public Contract(string number, DateTime date, int employerId)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Номер договора не может быть пустым");
        }
        if (employerId <= 0)
        {
            throw new ArgumentException("Укажите работодателя");
        }
        Number = number; 
        Date = date;
        EmployerId = employerId;
    }
}