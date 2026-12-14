using RecruitmentAgency.Data;

namespace RecruitmentAgency.Services;

public class NumberService
{
    private readonly DataStore _store;

    public NumberService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public string NextContractNumber(DateTime date)
    {
        int year = date.Year;
        int count = _store.Contracts.Count(c => c.Date.Year == year);
        return $"{count + 1}/{year}";
    }

    public string NextReceiptNumber(DateTime date)
    {
        int year = date.Year;
        int count = _store.Receipts.Count(r => r.Date.Year == year);
        return $"{count + 1}/{year}";
    }
}