using RecruitmentAgency.Data;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.Services;

// Регистрация договоров и заявок кандидатов: объединяет создание записи и выдачу номера.
public class RegistrationService
{
    private readonly DataStore _store;
    private readonly NumberService _numbers;

    public RegistrationService(DataStore store, NumberService numbers)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _numbers = numbers ?? throw new ArgumentNullException(nameof(numbers));
    }

    // Заключает договор с работодателем и присваивает ему номер.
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

    // Регистрирует заявку кандидата и сразу оформляет квитанцию об оплате.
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
