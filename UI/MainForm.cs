using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Главное окно программы: вкладки для всех разделов.
public class MainForm : Form
{
    private readonly DataStore _store;
    private readonly TabControl _tabs;

    public MainForm(DataStore store, AuthService auth, RegistrationService registration,
        MatchingService matching, PlacementService placements, DocumentService documents, User user)
    {
        _store = store;

        string role = user.Role == UserRole.Admin ? "администратор" : "сотрудник";
        Text = "Кадровое агентство - " + user.Login + " (" + role + ")";
        ClientSize = new Size(1000, 660);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _tabs = new TabControl();
        _tabs.Location = new Point(5, 5);
        _tabs.Size = new Size(990, 650);
        Controls.Add(_tabs);

        // Все вкладки наследуются от BaseTab, поэтому добавляются одинаково
        _tabs.TabPages.Add(new EmployersTab(store, registration));
        _tabs.TabPages.Add(new VacanciesTab(store));
        _tabs.TabPages.Add(new CandidatesTab(store, registration, matching, documents, user));
        _tabs.TabPages.Add(new MatchingTab(store, matching, placements));
        _tabs.TabPages.Add(new DocumentsTab(store, documents));
        if (user.Role == UserRole.Admin)
        {
            _tabs.TabPages.Add(new UsersTab(store, auth));
        }

        // При переключении вкладки она заново загружает данные
        _tabs.SelectedIndexChanged += TabChanged;
        // При закрытии окна сохраняем данные
        FormClosing += MainFormClosing;

        LoadSelectedTab();
    }

    private void TabChanged(object? sender, EventArgs e)
    {
        LoadSelectedTab();
    }

    // Вызывает LoadData у выбранной вкладки. Какая именно вкладка выбрана, знать не нужно:
    // у каждой вкладки свой LoadData (полиморфизм).
    private void LoadSelectedTab()
    {
        BaseTab? tab = _tabs.SelectedTab as BaseTab;
        if (tab != null)
        {
            tab.LoadData();
        }
    }

    private void MainFormClosing(object? sender, FormClosingEventArgs e)
    {
        _store.Save();
    }
}
