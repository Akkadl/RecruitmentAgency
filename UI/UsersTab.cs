using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Вкладка "Пользователи": добавление пользователей. Видна только администратору.
public class UsersTab : BaseTab
{
    private readonly AuthService _auth;
    private readonly TextBox _loginBox;
    private readonly TextBox _passwordBox;
    private readonly ComboBox _roleCombo;
    private readonly DataGridView _grid;

    public UsersTab(DataStore store, AuthService auth) : base("Пользователи", store)
    {
        _auth = auth;

        Ui.AddLabel(this, "Логин:", 10, 10, 120);
        _loginBox = Ui.AddBox(this, 135, 10, 200);
        Ui.AddLabel(this, "Пароль (от 6 символов):", 10, 40, 120);
        _passwordBox = Ui.AddBox(this, 135, 40, 200);
        _passwordBox.PasswordChar = '*';
        Ui.AddLabel(this, "Роль:", 10, 70, 120);
        _roleCombo = Ui.AddCombo(this, 135, 70, 200, new string[] { "Сотрудник", "Администратор" });
        Ui.AddButton(this, "Добавить пользователя", 135, 105, 200, AddUserClick);

        _grid = Ui.AddGrid(this, 10, 150, 950, 300);
    }

    public override void LoadData()
    {
        _grid.DataSource = _store.Users
            .Select(u => new
            {
                Номер = u.Id,
                Логин = u.Login,
                Роль = u.Role == UserRole.Admin ? "администратор" : "сотрудник"
            })
            .ToList();
    }

    private void AddUserClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            UserRole role = UserRole.Employee;
            if (_roleCombo.SelectedIndex == 1)
            {
                role = UserRole.Admin;
            }

            _auth.Register(_loginBox.Text.Trim(), _passwordBox.Text, role);
            _store.Save();

            _loginBox.Text = "";
            _passwordBox.Text = "";
            LoadData();
        });
    }
}
