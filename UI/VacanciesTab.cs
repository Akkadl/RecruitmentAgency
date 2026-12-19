using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.UI;

// Вкладка "Вакансии": добавление вакансии к договору.
public class VacanciesTab : BaseTab
{
    private readonly DataGridView _contractsGrid;
    private readonly DataGridView _vacanciesGrid;
    private readonly TextBox _positionBox;
    private readonly TextBox _placesBox;
    private readonly TextBox _salaryBox;
    private readonly TextBox _districtBox;
    private readonly ComboBox _genderCombo;
    private readonly TextBox _minAgeBox;
    private readonly TextBox _maxAgeBox;
    private readonly ComboBox _educationCombo;
    private readonly TextBox _experienceBox;

    public VacanciesTab(DataStore store) : base("Вакансии", store)
    {
        Ui.AddLabel(this, "Выберите договор, к которому относится вакансия:", 10, 5, 500);
        _contractsGrid = Ui.AddGrid(this, 10, 30, 950, 130);

        // Левая колонка
        Ui.AddLabel(this, "Профессия:", 10, 175);
        _positionBox = Ui.AddBox(this, 190, 175, 250);
        Ui.AddLabel(this, "Число мест:", 10, 205);
        _placesBox = Ui.AddBox(this, 190, 205, 250);
        Ui.AddLabel(this, "Зарплата:", 10, 235);
        _salaryBox = Ui.AddBox(this, 190, 235, 250);
        Ui.AddLabel(this, "Район города:", 10, 265);
        _districtBox = Ui.AddBox(this, 190, 265, 250);

        // Правая колонка
        Ui.AddLabel(this, "Требуемый пол:", 470, 175, 150);
        _genderCombo = Ui.AddCombo(this, 625, 175, 200, new string[] { "Не важен", "Мужской", "Женский" });
        Ui.AddLabel(this, "Минимальный возраст:", 470, 205, 150);
        _minAgeBox = Ui.AddBox(this, 625, 205, 100);
        Ui.AddLabel(this, "Максимальный возраст:", 470, 235, 150);
        _maxAgeBox = Ui.AddBox(this, 625, 235, 100);
        Ui.AddLabel(this, "Минимальное образование:", 470, 265, 150);
        _educationCombo = Ui.AddCombo(this, 625, 265, 200,
            new string[] { "Среднее", "Среднее специальное", "Высшее" });
        Ui.AddLabel(this, "Минимальный стаж (лет):", 470, 295, 150);
        _experienceBox = Ui.AddBox(this, 625, 295, 100);

        Ui.AddButton(this, "Добавить вакансию", 190, 295, 250, AddVacancyClick);

        _vacanciesGrid = Ui.AddGrid(this, 10, 340, 950, 240);
    }

    public override void LoadData()
    {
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

        _vacanciesGrid.DataSource = (from v in _store.Vacancies
                                     join c in _store.Contracts on v.ContractId equals c.Id
                                     join e in _store.Employers on c.EmployerId equals e.Id
                                     orderby v.Id
                                     select new
                                     {
                                         Номер = v.Id,
                                         Профессия = v.Position,
                                         Работодатель = e.Name,
                                         Мест = v.PlacesCount,
                                         Зарплата = v.Salary.ToString("N0"),
                                         Район = v.District,
                                         Статус = v.IsClosed ? "закрыта" : "открыта"
                                     }).ToList();
    }

    private void AddVacancyClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            int contractId = Ui.SelectedId(_contractsGrid);
            int places = Ui.ToInt(_placesBox, "Число мест");
            decimal salary = Ui.ToDecimal(_salaryBox, "Зарплата");
            int minAge = Ui.ToInt(_minAgeBox, "Минимальный возраст");
            int maxAge = Ui.ToInt(_maxAgeBox, "Максимальный возраст");
            int experience = Ui.ToInt(_experienceBox, "Минимальный стаж");

            // Пункт списка "Не важен" (номер 0) означает, что пол не задан - null
            Gender? gender = null;
            if (_genderCombo.SelectedIndex == 1)
            {
                gender = Gender.Male;
            }
            else if (_genderCombo.SelectedIndex == 2)
            {
                gender = Gender.Female;
            }

            // Номер пункта списка совпадает с номером значения перечисления
            Education education = (Education)_educationCombo.SelectedIndex;

            Vacancy vacancy = new Vacancy(contractId, _positionBox.Text.Trim(), places, salary,
                _districtBox.Text.Trim(), gender, minAge, maxAge, education, experience);
            _store.AddVacancy(vacancy);
            _store.Save();

            LoadData();
        });
    }
}
