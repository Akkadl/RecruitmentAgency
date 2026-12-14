using RecruitmentAgency.Models;

namespace RecruitmentAgency.Data;

public class DataStore
{
    private readonly List<Employer> _employers = new();
    private readonly List<Contract> _contracts = new();
    private readonly List<Vacancy> _vacancies = new();
    private readonly List<Candidate> _candidates = new();
    private readonly List<JobRequest> _jobRequests = new();
    private readonly List<Receipt> _receipts = new();
    private readonly List<Placement> _placements = new();
    private readonly List<User> _users = new();

    public IReadOnlyList<Employer> Employers => _employers;
    public IReadOnlyList<Contract> Contracts => _contracts;
    public IReadOnlyList<Vacancy> Vacancies => _vacancies;
    public IReadOnlyList<Candidate> Candidates => _candidates;
    public IReadOnlyList<JobRequest> JobRequests => _jobRequests;
    public IReadOnlyList<Receipt> Receipts => _receipts;
    public IReadOnlyList<Placement> Placements => _placements;
    public IReadOnlyList<User> Users => _users;

    public void AddEmployer(Employer employer) => Add(_employers, employer);
    public void AddContract(Contract contract) => Add(_contracts, contract);
    public void AddVacancy(Vacancy vacancy) => Add(_vacancies, vacancy);
    public void AddCandidate(Candidate candidate) => Add(_candidates, candidate);
    public void AddJobRequest(JobRequest jobRequest) => Add(_jobRequests, jobRequest);
    public void AddReceipt(Receipt receipt) => Add(_receipts, receipt);
    public void AddPlacement(Placement placement) => Add(_placements, placement);
    public void AddUser(User user) => Add(_users, user);

    private static void Add<T>(List<T> list, T item) where T : Entity
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        int nextId = list.Count == 0 ? 1 : list.Max(e => e.Id) + 1;
        item.SetId(nextId);
        list.Add(item);
    }
}