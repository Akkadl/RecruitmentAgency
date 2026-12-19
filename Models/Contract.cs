namespace RecruitmentAgency.Models;

// Договор между агентством и работодателем. Номер имеет вид "порядковый номер/год".
public class Contract : Entity
{
    // Номер договора, дата подписания и номер работодателя (Id).
    public string Number { get; private set; }
    public DateTime Date { get; private set; }
    public int EmployerId { get; private set; }

    // Создаёт договор. Сначала проверяются данные, и только потом присваиваются свойства.
    public Contract(string number, DateTime date, int employerId)
    {
        // Проверка входных данных: неверные данные - исключение, объект не создаётся.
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
