using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Вкладка "Кандидаты": резюме, поиск, заявка с квитанцией, удаление.
public class CandidatesTab : BaseTab
{
    private readonly RegistrationService _registration;
    private readonly MatchingService _matching;
    private readonly DocumentService _documents;
    private readonly User _user;

    private readonly TextBox _lastNameBox;
    private readonly TextBox _firstNameBox;
    private readonly TextBox _middleNameBox;
    private readonly TextBox _addressBox;
    private readonly TextBox _phoneBox;
    private readonly TextBox _emailBox;
    private readonly ComboBox _genderCombo;
    private readonly TextBox _birthDateBox;
    private readonly ComboBox _educationCombo;
    private readonly TextBox _positionBox;
    private readonly TextBox _experienceBox;
    private readonly TextBox _minSalaryBox;
    private readonly TextBox _districtBox;

    private readonly TextBox _searchPositionBox;
    private readonly TextBox _searchSalaryBox;
    private readonly ComboBox _searchEducationCombo;

    private readonly DataGridView _grid;
    private readonly TextBox _amountBox;
    private readonly TextBox _paymentDateBox;

    public CandidatesTab(DataStore store, RegistrationService registration, MatchingService matching,
        DocumentService documents, User user) : base("Кандидаты", store)
    {
        _registration = registration;
        _matching = matching;
        _documents = documents;
        _user = user;

        // Левая колонка
        Ui.AddLabel(this, "Фамилия:", 10, 10);
        _lastNameBox = Ui.AddBox(this, 190, 10, 250);
        Ui.AddLabel(this, "Имя:", 10, 40);
        _firstNameBox = Ui.AddBox(this, 190, 40, 250);
        Ui.AddLabel(this, "Отчество:", 10, 70);
        _middleNameBox = Ui.AddBox(this, 190, 70, 250);
        Ui.AddLabel(this, "Адрес:", 10, 100);
        _addressBox = Ui.AddBox(this, 190, 100, 250);
        Ui.AddLabel(this, "Телефон:", 10, 130);
        _phoneBox = Ui.AddBox(this, 190, 130, 250);
        Ui.AddLabel(this, "E-mail:", 10, 160);
        _emailBox = Ui.AddBox(this, 190, 160, 250);

        // Правая колонка
        Ui.AddLabel(this, "Пол:", 470, 10, 150);
        _genderCombo = Ui.AddCombo(this, 625, 10, 200, new string[] { "Мужской", "Женский" });
        Ui.AddLabel(this, "Дата рождения (дд.мм.гггг):", 470, 40, 150);
        _birthDateBox = Ui.AddBox(this, 625, 40, 120);
        Ui.AddLabel(this, "Образование:", 470, 70, 150);
        _educationCombo = Ui.AddCombo(this, 625, 70, 200,
            new string[] { "Среднее", "Среднее специальное", "Высшее" });
        Ui.AddLabel(this, "Желаемая профессия:", 470, 100, 150);
        _positionBox = Ui.AddBox(this, 625, 100, 330);
        Ui.AddLabel(this, "Стаж (лет):", 470, 130, 150);
        _experienceBox = Ui.AddBox(this, 625, 130, 100);
        Ui.AddLabel(this, "Минимальная зарплата:", 470, 160, 150);
        _minSalaryBox = Ui.AddBox(this, 625, 160, 120);
        Ui.AddLabel(this, "Желаемый район:", 470, 190, 150);
        _districtBox = Ui.AddBox(this, 625, 190, 200);

        Ui.AddButton(this, "Добавить кандидата", 190, 190, 250, AddCandidateClick);

        // Поиск: все условия необязательные
        Ui.AddLabel(this, "Профессия (часть названия):", 10, 235, 180);
        _searchPositionBox = Ui.AddBox(this, 190, 235, 140);
        Ui.AddLabel(this, "Макс. зарплата:", 345, 235, 100);
        _searchSalaryBox = Ui.AddBox(this, 445, 235, 80);
        Ui.AddLabel(this, "Образование:", 540, 235, 90);
        _searchEducationCombo = Ui.AddCombo(this, 630, 235, 170,
            new string[] { "Любое", "Среднее", "Среднее специальное", "Высшее" });
        Ui.AddButton(this, "Найти", 815, 233, 70, SearchClick);
        Ui.AddButton(this, "Все", 890, 233, 70, ShowAllClick);

        _grid = Ui.AddGrid(this, 10, 275, 950, 225);

        // Действия с выбранным кандидатом
        Ui.AddLabel(this, "Сумма взноса:", 10, 512, 100);
        _amountBox = Ui.AddBox(this, 115, 512, 80);
        Ui.AddLabel(this, "Дата оплаты:", 210, 512, 95);
        _paymentDateBox = Ui.AddBox(this, 310, 512, 90);
        Ui.AddButton(this, "Заявка и квитанция", 415, 510, 170, RegisterRequestClick);
        Ui.AddButton(this, "Резюме", 595, 510, 100, ResumeClick);
        Ui.AddButton(this, "Удалить кандидата", 705, 510, 170, DeleteClick);
    }

    public override void LoadData()
    {
        ShowCandidates(_store.Candidates);
    }

    // Показывает переданных кандидатов в таблице.
    private void ShowCandidates(IEnumerable<Candidate> candidates)
    {
        _grid.DataSource = candidates
            .OrderBy(c => c.LastName)
            .Select(c => new
            {
                Номер = c.Id,
                ФИО = (c.LastName + " " + c.FirstName + " " + c.MiddleName).Trim(),
                Возраст = c.Age,
                Профессия = c.DesiredPosition,
                Район = c.DesiredDistrict,
                Зарплата = c.MinSalary.ToString("N0"),
                Стаж = c.Experience,
                Статус = StatusText(c.Status)
            })
            .ToList();
    }

    private static string StatusText(CandidateStatus status)
    {
        switch (status)
        {
            case CandidateStatus.Active:
                return "основной";
            case CandidateStatus.Hired:
                return "устроенный";
            default:
                return "удалённый";
        }
    }

    // Возвращает кандидата, выбранного в таблице.
    private Candidate GetSelectedCandidate()
    {
        int id = Ui.SelectedId(_grid);
        Candidate? candidate = _store.Candidates.FirstOrDefault(c => c.Id == id);
        if (candidate == null)
        {
            throw new InvalidOperationException("Кандидат не найден.");
        }
        return candidate;
    }

    private void AddCandidateClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Gender gender = Gender.Male;
            if (_genderCombo.SelectedIndex == 1)
            {
                gender = Gender.Female;
            }
            DateTime birthDate = Ui.ToDate(_birthDateBox, "Дата рождения");
            Education education = (Education)_educationCombo.SelectedIndex;
            int experience = Ui.ToInt(_experienceBox, "Стаж");
            decimal minSalary = Ui.ToDecimal(_minSalaryBox, "Минимальная зарплата");

            Candidate candidate = new Candidate(_lastNameBox.Text.Trim(), _firstNameBox.Text.Trim(),
                _middleNameBox.Text.Trim(), _addressBox.Text.Trim(), _phoneBox.Text.Trim(),
                _emailBox.Text.Trim(), gender, birthDate, education, _positionBox.Text.Trim(),
                experience, minSalary, _districtBox.Text.Trim());
            _store.AddCandidate(candidate);
            _store.Save();

            ClearFields();
            LoadData();
        });
    }

    private void SearchClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            string? position = null;
            if (_searchPositionBox.Text.Trim() != "")
            {
                position = _searchPositionBox.Text.Trim();
            }

            decimal? maxSalary = null;
            if (_searchSalaryBox.Text.Trim() != "")
            {
                maxSalary = Ui.ToDecimal(_searchSalaryBox, "Макс. зарплата");
            }

            // Пункт "Любое" (номер 0) означает, что образование не важно
            Education? education = null;
            if (_searchEducationCombo.SelectedIndex > 0)
            {
                education = (Education)(_searchEducationCombo.SelectedIndex - 1);
            }

            ShowCandidates(_matching.SearchCandidates(position, education, maxSalary));
        });
    }

    private void ShowAllClick(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void RegisterRequestClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Candidate candidate = GetSelectedCandidate();
            decimal amount = Ui.ToDecimal(_amountBox, "Сумма взноса");
            DateTime date = Ui.ToDateOrToday(_paymentDateBox, "Дата оплаты");

            Receipt receipt = _registration.RegisterJobRequest(candidate, amount, date);
            _store.Save();

            // Показываем квитанцию в отдельном окне
            string text = _documents.BuildReceipt(receipt);
            TextForm form = new TextForm("Квитанция", text, _documents, "Квитанция " + receipt.Number + ".txt");
            form.ShowDialog();
        });
    }

    private void ResumeClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Candidate candidate = GetSelectedCandidate();
            string text = _documents.BuildResume(candidate);
            TextForm form = new TextForm("Резюме", text, _documents, "Резюме " + candidate.LastName + ".txt");
            form.ShowDialog();
        });
    }

    private void DeleteClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            // Удалять может только администратор
            if (_user.Role != UserRole.Admin)
            {
                throw new InvalidOperationException("Недостаточно прав: удалять может только администратор.");
            }

            Candidate candidate = GetSelectedCandidate();
            if (!Ui.Confirm("Удалить кандидата " + candidate.LastName + "?"))
            {
                return;
            }

            candidate.MarkDeleted();
            _store.Save();
            LoadData();
        });
    }

    private void ClearFields()
    {
        _lastNameBox.Text = "";
        _firstNameBox.Text = "";
        _middleNameBox.Text = "";
        _addressBox.Text = "";
        _phoneBox.Text = "";
        _emailBox.Text = "";
        _birthDateBox.Text = "";
        _positionBox.Text = "";
        _experienceBox.Text = "";
        _minSalaryBox.Text = "";
        _districtBox.Text = "";
    }
}
