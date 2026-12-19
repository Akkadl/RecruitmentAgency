using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Окно входа. При первом запуске (пользователей ещё нет) создаёт администратора.
public class LoginForm : Form
{
    private readonly AuthService _auth;
    private readonly DataStore _store;
    private readonly TextBox _loginBox;
    private readonly TextBox _passwordBox;
    private readonly bool _firstRun;
    private int _attempts = 0;

    // Пользователь, который вошёл в систему (после успешного входа)
    public User? LoggedUser { get; private set; }

    public LoginForm(AuthService auth, DataStore store)
    {
        _auth = auth;
        _store = store;
        _firstRun = !auth.HasUsers();

        Text = "Кадровое агентство - вход";
        ClientSize = new Size(380, 190);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        if (_firstRun)
        {
            Ui.AddLabel(this, "Первый запуск: создайте администратора", 20, 15, 340);
        }
        else
        {
            Ui.AddLabel(this, "Введите логин и пароль", 20, 15, 340);
        }

        Ui.AddLabel(this, "Логин:", 20, 55, 80);
        _loginBox = Ui.AddBox(this, 110, 55, 240);

        Ui.AddLabel(this, "Пароль:", 20, 90, 80);
        _passwordBox = Ui.AddBox(this, 110, 90, 240);
        // Вместо символов пароля показываются звёздочки
        _passwordBox.PasswordChar = '*';

        string buttonText = _firstRun ? "Создать администратора" : "Войти";
        Button button = Ui.AddButton(this, buttonText, 110, 135, 200, OkClick);
        // Enter нажимает эту кнопку
        AcceptButton = button;
    }

    private void OkClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            string login = _loginBox.Text.Trim();
            string password = _passwordBox.Text;

            if (_firstRun)
            {
                LoggedUser = _auth.Register(login, password, UserRole.Admin);
                _store.Save();
                DialogResult = DialogResult.OK;
                return;
            }

            User? user = _auth.Login(login, password);
            if (user != null)
            {
                LoggedUser = user;
                DialogResult = DialogResult.OK;
                return;
            }

            // Не говорим, что именно неверно: логин или пароль
            _attempts++;
            Ui.ShowError($"Неверный логин или пароль (попытка {_attempts} из 3).");
            _passwordBox.Text = "";
            if (_attempts >= 3)
            {
                DialogResult = DialogResult.Cancel;
            }
        });
    }
}
