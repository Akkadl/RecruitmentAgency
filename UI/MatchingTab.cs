using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Вкладка "Подбор и трудоустройство": автоподбор, приём на работу, гонорар, увольнение.
public class MatchingTab : BaseTab
{
    private readonly MatchingService _matching;
    private readonly PlacementService _placements;

    private readonly DataGridView _vacanciesGrid;
    private readonly DataGridView _matchesGrid;
    private readonly DataGridView _placementsGrid;
    private readonly TextBox _feeBox;
    private readonly TextBox _hireDateBox;
    private readonly TextBox _fireDateBox;

    public MatchingTab(DataStore store, MatchingService matching, PlacementService placements)
        : base("Подбор и трудоустройство", store)
    {
        _matching = matching;
        _placements = placements;

        // Открытые вакансии
        Ui.AddLabel(this, "Открытые вакансии:", 10, 5, 300);
        _vacanciesGrid = Ui.AddGrid(this, 10, 28, 950, 120);
        Ui.AddButton(this, "Подобрать кандидатов на выбранную вакансию", 10, 153, 360, MatchClick);

        // Подходящие кандидаты
        _matchesGrid = Ui.AddGrid(this, 10, 190, 950, 120);

        // Приём на работу
        Ui.AddLabel(this, "Гонорар агентству:", 10, 320, 130);
        _feeBox = Ui.AddBox(this, 145, 320, 90);
        Ui.AddLabel(this, "Дата приёма:", 250, 320, 90);
        _hireDateBox = Ui.AddBox(this, 345, 320, 90);
        Ui.AddButton(this, "Принять выбранного кандидата", 450, 318, 250, HireClick);

        // Принятые на работу
        _placementsGrid = Ui.AddGrid(this, 10, 358, 950, 170);

        Ui.AddButton(this, "Оплата гонорара получена", 10, 538, 220, FeePaidClick);
        Ui.AddLabel(this, "Дата увольнения:", 260, 541, 120);
        _fireDateBox = Ui.AddBox(this, 385, 541, 90);
        Ui.AddButton(this, "Зарегистрировать увольнение", 490, 538, 230, DismissClick);
    }

    public override void LoadData()
    {
        _vacanciesGrid.DataSource = (from v in _store.Vacancies
                                     join c in _store.Contracts on v.ContractId equals c.Id
                                     join e in _store.Employers on c.EmployerId equals e.Id
                                     where !v.IsClosed
                                     orderby v.Id
                                     select new
                                     {
                                         Номер = v.Id,
                                         Профессия = v.Position,
                                         Работодатель = e.Name,
                                         Зарплата = v.Salary.ToString("N0"),
                                         Район = v.District
                                     }).ToList();

        _placementsGrid.DataSource = (from p in _store.Placements
                                      join c in _store.Candidates on p.CandidateId equals c.Id
                                      join v in _store.Vacancies on p.VacancyId equals v.Id
                                      orderby p.HireDate
                                      select new
                                      {
                                          Номер = p.Id,
                                          Кандидат = (c.LastName + " " + c.FirstName).Trim(),
                                          Профессия = v.Position,
                                          Принят = p.HireDate.ToString("dd.MM.yyyy"),
                                          Гонорар = p.Fee.ToString("N0"),
                                          Оплачен = p.IsFeePaid ? "да" : "нет",
                                          Уволен = p.FireDate.HasValue ? p.FireDate.Value.ToString("dd.MM.yyyy") : "-"
                                      }).ToList();

        // Список найденных кандидатов очищаем: он мог устареть
        _matchesGrid.DataSource = null;
    }

    private Vacancy GetSelectedVacancy()
    {
        int id = Ui.SelectedId(_vacanciesGrid);
        Vacancy? vacancy = _store.Vacancies.FirstOrDefault(v => v.Id == id);
        if (vacancy == null)
        {
            throw new InvalidOperationException("Вакансия не найдена.");
        }
        return vacancy;
    }

    private Placement GetSelectedPlacement()
    {
        int id = Ui.SelectedId(_placementsGrid);
        Placement? placement = _store.Placements.FirstOrDefault(p => p.Id == id);
        if (placement == null)
        {
            throw new InvalidOperationException("Запись о приёме не найдена.");
        }
        return placement;
    }

    private void MatchClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Vacancy vacancy = GetSelectedVacancy();
            List<Candidate> found = _matching.FindForVacancy(vacancy);

            _matchesGrid.DataSource = found
                .Select(c => new
                {
                    Номер = c.Id,
                    ФИО = (c.LastName + " " + c.FirstName + " " + c.MiddleName).Trim(),
                    Возраст = c.Age,
                    Стаж = c.Experience,
                    Зарплата = c.MinSalary.ToString("N0")
                })
                .ToList();

            if (found.Count == 0)
            {
                Ui.ShowInfo("Подходящих кандидатов нет.");
            }
        });
    }

    private void HireClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Vacancy vacancy = GetSelectedVacancy();
            int candidateId = Ui.SelectedId(_matchesGrid);
            Candidate? candidate = _store.Candidates.FirstOrDefault(c => c.Id == candidateId);
            if (candidate == null)
            {
                throw new InvalidOperationException("Кандидат не найден.");
            }

            decimal fee = Ui.ToDecimal(_feeBox, "Гонорар");
            DateTime hireDate = Ui.ToDateOrToday(_hireDateBox, "Дата приёма");

            _placements.Hire(candidate, vacancy, fee, hireDate);
            _store.Save();

            LoadData();
            Ui.ShowInfo("Кандидат принят. Вакансия закрыта.");
        });
    }

    private void FeePaidClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Placement placement = GetSelectedPlacement();
            _placements.RegisterFee(placement);
            _store.Save();
            LoadData();
        });
    }

    private void DismissClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            Placement placement = GetSelectedPlacement();
            DateTime fireDate = Ui.ToDateOrToday(_fireDateBox, "Дата увольнения");

            bool freeReplacement = _placements.Dismiss(placement, fireDate);
            _store.Save();

            if (freeReplacement && Ui.Confirm("Положена бесплатная замена. Открыть новую вакансию?"))
            {
                _placements.CreateReplacementVacancy(placement);
                _store.Save();
            }

            LoadData();
        });
    }
}
