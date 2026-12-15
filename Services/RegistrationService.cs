using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

public class RegistrationService
{
    private readonly DataStore _store;
    private readonly NumberService _numbers;

    public RegistrationService(DataStore store, NumberService numbers)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _numbers = numbers ?? throw new ArgumentNullException(nameof(numbers));
    }

    public Contract SignContract(Employer employer, DateTime date)
    {
        if (employer == null)
        {
            throw new ArgumentNullException(nameof(employer));
        }

        string number = _numbers.NextContractNumber(date);
        Contract contract = new Contract(number, date, employer.Id);
        _store.AddContract(contract);
        return contract;
    }

    public Receipt RegisterJobRequest(Candidate candidate, decimal amount, DateTime date)
    {
        if (candidate == null)
        {
            throw new ArgumentNullException(nameof(candidate));
        }
        if (candidate.Status != CandidateStatus.Active)
        {
            throw new InvalidOperationException("Заявку может подать только активный кандидат");
        }
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма взноса должна быть больше нуля");
        }

        JobRequest request = new JobRequest(candidate.Id, date);
        _store.AddJobRequest(request);

        string number = _numbers.NextReceiptNumber(date);
        Receipt receipt = new Receipt(number, request.Id, amount, date);
        _store.AddReceipt(receipt);

        return receipt;
    }
}