using RecruitmentAgency.Data;
using RecruitmentAgency.Services;
using RecruitmentAgency.UI;

// Точка входа. Включаем стандартный вид элементов Windows.
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);

// Файл данных лежит рядом с программой. Загружаем данные, сохранённые при прошлом запуске.
string dataFile = Path.Combine(AppContext.BaseDirectory, "data.json");
DataStore store = new DataStore(dataFile);

try
{
    store.Load();
}
catch (InvalidOperationException ex)
{
    // Файл повреждён: не запускаемся, чтобы не затереть данные
    MessageBox.Show(ex.Message + "\nПроверьте файл: " + dataFile, "Ошибка данных",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
    return;
}

// Создаём сервисы, передавая им общее хранилище (внедрение зависимостей через конструктор).
NumberService numbers = new NumberService(store);
RegistrationService registration = new RegistrationService(store, numbers);
MatchingService matching = new MatchingService(store);
PlacementService placements = new PlacementService(store);
DocumentService documents = new DocumentService(store);
AuthService auth = new AuthService(store);

// Сначала окно входа. Если вход не выполнен, программа закрывается.
LoginForm loginForm = new LoginForm(auth, store);
if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedUser == null)
{
    return;
}

// Затем главное окно.
Application.Run(new MainForm(store, auth, registration, matching, placements, documents, loginForm.LoggedUser));
