using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Вкладка "Работодатели": добавление работодателя и заключение договора.
public class EmployersTab : BaseTab
{
    private readonly RegistrationService _registration;

    private readonly TextBox _nameBox;
    private readonly TextBox _legalFormBox;
    private readonly TextBox _ownershipBox;
    private readonly TextBox _addressBox;
    private readonly TextBox _phoneBox;
    private readonly TextBox _emailBox;
    private readonly TextBox _inspectorBox;
    private readonly TextBox _contractDateBox;
    private readonly DataGridView _employersGrid;
    private readonly DataGridView _contractsGrid;

    public EmployersTab(DataStore store, RegistrationService registration) : base("Работодатели", store)
    {
        _registration = registration;

        // Левая колонка полей ввода
        Ui.AddLabel(this, "Название:", 10, 10);
        _nameBox = Ui.AddBox(this, 190, 10, 250);
        Ui.AddLabel(this, "Организационно-правовая форма:", 10, 40);
        _legalFormBox = Ui.AddBox(this, 190, 40, 250);
        Ui.AddLabel(this, "Форма собственности:", 10, 70);
        _ownershipBox = Ui.AddBox(this, 190, 70, 250);
        Ui.AddLabel(this, "Адрес:", 10, 100);
        _addressBox = Ui.AddBox(this, 190, 100, 250);

        // Правая колонка
        Ui.AddLabel(this, "Телефон отдела кадров:", 470, 10, 150);
        _phoneBox = Ui.AddBox(this, 625, 10, 330);
        Ui.AddLabel(this, "E-mail:", 470, 40, 150);
        _emailBox = Ui.AddBox(this, 625, 40, 330);
        Ui.AddLabel(this, "ФИО инспектора:", 470, 70, 150);
        _inspectorBox = Ui.AddBox(this, 625, 70, 330);
        Ui.AddButton(this, "Добавить работодателя", 625, 100, 200, AddEmployerClick);

        // Таблица работодателей
        _employersGrid = Ui.AddGrid(this, 10, 140, 950, 170);

        // Договор заключается с работодателем, выбранным в таблице
        Ui.AddLabel(this, "Дата договора (пусто - сегодня):", 10, 322, 230);
        _contractDateBox = Ui.AddBox(this, 245, 322, 100);
        Ui.AddButton(this, "Заключить договор с выбранным работодателем", 360, 320, 340, SignContractClick);

        // Таблица договоров
        _contractsGrid = Ui.AddGrid(this, 10, 360, 950, 220);
    }

    // Заполняет таблицы данными из хранилища (запросы LINQ).
    public override void LoadData()
    {
        _employersGrid.DataSource = _store.Employers
            .Select(e => new
            {
                Номер = e.Id,
                Название = e.Name,
                Форма = e.LegalForm,
                Собственность = e.OwnershipForm,
                Адрес = e.Address,
                Телефон = e.Phone,
                Email = e.Email,
                Инспектор = e.InspectorName
            })
            .ToList();

        _contractsGrid.DataSource = (from c in _store.Contracts
                                     join e in _store.Employers on c.EmployerId equals e.Id
                                     orderby c.Date
                                     select new
                                     {
                                         Номер = c.Id,
                                         Договор = c.Number,
                                         Дата = c.Date.ToString("dd.MM.yyyy"),
                                         Работодатель = e.Name
                                     }).ToList();
    }

    private void AddEmployerClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            // Если данные неверны, конструктор выбросит исключение, и запись не добавится
            Employer employer = new Employer(_nameBox.Text.Trim(), _legalFormBox.Text.Trim(),
                _ownershipBox.Text.Trim(), _addressBox.Text.Trim(), _phoneBox.Text.Trim(),
                _emailBox.Text.Trim(), _inspectorBox.Text.Trim());
            _store.AddEmployer(employer);
            _store.Save();

            ClearFields();
            LoadData();
        });
    }

    private void SignContractClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            int employerId = Ui.SelectedId(_employersGrid);
            Employer? employer = _store.Employers.FirstOrDefault(x => x.Id == employerId);
            if (employer == null)
            {
                throw new InvalidOperationException("Работодатель не найден.");
            }

            DateTime date = Ui.ToDateOrToday(_contractDateBox, "Дата договора");
            Contract contract = _registration.SignContract(employer, date);
            _store.Save();

            LoadData();
            Ui.ShowInfo("Заключён договор № " + contract.Number);
        });
    }

    private void ClearFields()
    {
        _nameBox.Text = "";
        _legalFormBox.Text = "";
        _ownershipBox.Text = "";
        _addressBox.Text = "";
        _phoneBox.Text = "";
        _emailBox.Text = "";
        _inspectorBox.Text = "";
    }
}
