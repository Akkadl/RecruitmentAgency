namespace RecruitmentAgency.Models;

public class Employer : Entity
{
    public string Name { get; private set; }
    public string LegalForm { get; private set; }// (организационно-правовая форма, например ООО)
    public string OwnershipForm { get; private set; } // ФОрма собственности 
    public string Address { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }
    public string InspectorName { get; private set; }

    public Employer(string name, string legalForm, string ownershipForm, string address, string phone
    , string email, string inspectorName)
    {
        Name = name;
        LegalForm = legalForm;
        OwnershipForm = ownershipForm;
        Address = address;
        Phone = phone;
        Email = email;
        InspectorName = inspectorName;
    }
}