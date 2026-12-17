using System.Text;
using RecruitmentAgency.Data;
using RecruitmentAgency.Services;
using RecruitmentAgency.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string dataFile = Path.Combine(AppContext.BaseDirectory, "data.json");
DataStore store = new DataStore(dataFile);

try
{
    store.Load();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine("Программа остановлена, чтобы не потерять данные. Проверьте файл: " + dataFile);
    return;
}

NumberService numbers = new NumberService(store);
RegistrationService registration = new RegistrationService(store, numbers);
MatchingService matching = new MatchingService(store);
PlacementService placements = new PlacementService(store);
DocumentService documents = new DocumentService(store);
AuthService auth = new AuthService(store);

MainMenu mainMenu = new MainMenu(store, auth, registration, matching, placements, documents);

try
{
    mainMenu.Run();
}
catch (EndOfStreamException)
{
    store.Save();
    Console.WriteLine();
    Console.WriteLine("Ввод завершён. Данные сохранены.");
}
