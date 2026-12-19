using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Data;

// Хранилище данных программы. Держит все списки в памяти, выдаёт их только для чтения
// и умеет сохранять данные в файл JSON и загружать их при следующем запуске.
public class DataStore
{
    // Путь к файлу данных.
    private readonly string _filePath;

    // Закрытые списки: изменить их можно только через методы Add... этого класса.
    private readonly List<Employer> _employers = new();
    private readonly List<Contract> _contracts = new();
    private readonly List<Vacancy> _vacancies = new();
    private readonly List<Candidate> _candidates = new();
    private readonly List<JobRequest> _jobRequests = new();
    private readonly List<Receipt> _receipts = new();
    private readonly List<Placement> _placements = new();
    private readonly List<User> _users = new();

    // Открытые свойства: списки доступны только для чтения и поиска.
    public IReadOnlyList<Employer> Employers => _employers;
    public IReadOnlyList<Contract> Contracts => _contracts;
    public IReadOnlyList<Vacancy> Vacancies => _vacancies;
    public IReadOnlyList<Candidate> Candidates => _candidates;
    public IReadOnlyList<JobRequest> JobRequests => _jobRequests;
    public IReadOnlyList<Receipt> Receipts => _receipts;
    public IReadOnlyList<Placement> Placements => _placements;
    public IReadOnlyList<User> Users => _users;

    // Создаёт хранилище, привязанное к файлу данных.
    public DataStore(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Не указан путь к файлу данных");
        }
        _filePath = filePath;
    }

    // Методы добавления. Каждый делегирует работу обобщённому методу Add<T>.
    public void AddEmployer(Employer employer) => Add(_employers, employer);
    public void AddContract(Contract contract) => Add(_contracts, contract);
    public void AddVacancy(Vacancy vacancy) => Add(_vacancies, vacancy);
    public void AddCandidate(Candidate candidate) => Add(_candidates, candidate);
    public void AddJobRequest(JobRequest jobRequest) => Add(_jobRequests, jobRequest);
    public void AddReceipt(Receipt receipt) => Add(_receipts, receipt);
    public void AddPlacement(Placement placement) => Add(_placements, placement);
    public void AddUser(User user) => Add(_users, user);

    // Сохраняет все данные в файл. Запись идёт во временный файл, который затем
    // заменяет основной: при сбое старые данные не будут повреждены.
    public void Save()
    {
        Snapshot snapshot = new Snapshot
        {
            Employers = _employers,
            Contracts = _contracts,
            Vacancies = _vacancies,
            Candidates = _candidates,
            JobRequests = _jobRequests,
            Receipts = _receipts,
            Placements = _placements,
            Users = _users
        };

        string json = JsonSerializer.Serialize(snapshot, CreateOptions());
        string tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _filePath, overwrite: true);
    }

    // Загружает данные из файла. Если файла нет (первый запуск), ничего не делает.
    // Если файл повреждён, выбрасывает исключение, чтобы не затереть данные пустыми.
    public void Load()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        Snapshot? snapshot;
        try
        {
            string json = File.ReadAllText(_filePath);
            snapshot = JsonSerializer.Deserialize<Snapshot>(json, CreateOptions());
        }
        catch (Exception ex) when (ex is JsonException || ex is ArgumentException)
        {
            throw new InvalidOperationException("Файл данных повреждён: " + ex.Message);
        }

        if (snapshot == null)
        {
            throw new InvalidOperationException("Файл данных пуст");
        }

        Replace(_employers, snapshot.Employers);
        Replace(_contracts, snapshot.Contracts);
        Replace(_vacancies, snapshot.Vacancies);
        Replace(_candidates, snapshot.Candidates);
        Replace(_jobRequests, snapshot.JobRequests);
        Replace(_receipts, snapshot.Receipts);
        Replace(_placements, snapshot.Placements);
        Replace(_users, snapshot.Users);
    }

    // Добавляет любую сущность в список: проверяет её, выдаёт следующий Id и вставляет.
    // Ограничение "where T : Entity" допускает только наследников Entity.
    private static void Add<T>(List<T> list, T item) where T : Entity
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        // Следующий номер = максимальный существующий + 1 (для пустого списка - 1).
        int nextId = list.Count == 0 ? 1 : list.Max(e => e.Id) + 1;
        item.SetId(nextId);
        list.Add(item);
    }

    // Заменяет содержимое списка загруженными данными.
    private static void Replace<T>(List<T> target, List<T> source)
    {
        target.Clear();
        target.AddRange(source);
    }

    // Настройки сериализации JSON: читаемый вид, кириллица без экранирования и
    // возможность записывать свойства с закрытыми set.
    private static JsonSerializerOptions CreateOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers = { AllowPrivateSetters }
            }
        };
    }

    // Позволяет десериализатору записывать значения в свойства с private set (с помощью рефлексии).
    // Свойства без set (вычисляемые, например Age) в файл не записываются.
    private static void AllowPrivateSetters(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        foreach (JsonPropertyInfo property in typeInfo.Properties)
        {
            if (property.Set == null && property.AttributeProvider is PropertyInfo info)
            {
                PropertyInfo? declared = info.DeclaringType?.GetProperty(
                    info.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                MethodInfo? setter = declared?.GetSetMethod(nonPublic: true);
                if (setter != null)
                {
                    property.Set = (obj, value) => setter.Invoke(obj, new[] { value });
                }
            }

            if (property.Set == null)
            {
                property.ShouldSerialize = (_, _) => false;
            }
        }
    }

    // Снимок всех данных программы - то, что целиком записывается в файл.
    private class Snapshot
    {
        public List<Employer> Employers { get; set; } = new();
        public List<Contract> Contracts { get; set; } = new();
        public List<Vacancy> Vacancies { get; set; } = new();
        public List<Candidate> Candidates { get; set; } = new();
        public List<JobRequest> JobRequests { get; set; } = new();
        public List<Receipt> Receipts { get; set; } = new();
        public List<Placement> Placements { get; set; } = new();
        public List<User> Users { get; set; } = new();
    }
}
