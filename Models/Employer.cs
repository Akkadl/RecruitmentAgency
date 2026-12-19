namespace RecruitmentAgency.Models;

// Работодатель: организация, которая заключает договор с агентством.
public class Employer : Entity
{
    // Реквизиты работодателя. Менять их после создания объекта напрямую нельзя (private set).
    public string Name { get; private set; }
    public string LegalForm { get; private set; }
    public string OwnershipForm { get; private set; }
    public string Address { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }
    public string InspectorName { get; private set; }

    // Создаёт работодателя из переданных реквизитов.
    public Employer(string name, string legalForm, string ownershipForm, string address, string phone,
        string email, string inspectorName)
    {
        // Проверка данных: название обязательно, нужен хотя бы один контакт
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Укажите название работодателя");
        }
        if (string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Укажите телефон или e-mail работодателя");
        }

        Name = name;
        LegalForm = legalForm;
        OwnershipForm = ownershipForm;
        Address = address;
        Phone = phone;
        Email = email;
        InspectorName = inspectorName;
    }
}
