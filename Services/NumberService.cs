using RecruitmentAgency.Data;

namespace RecruitmentAgency.Services;

// Формирует номера документов вида "порядковый номер/год".
public class NumberService
{
    private readonly DataStore _store;

    public NumberService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    // Следующий номер договора: количество договоров этого года + 1.
    public string NextContractNumber(DateTime date)
    {
        int year = date.Year;
        int count = _store.Contracts.Count(c => c.Date.Year == year);
        return $"{count + 1}/{year}";
    }

    // Следующий номер квитанции: количество квитанций этого года + 1.
    public string NextReceiptNumber(DateTime date)
    {
        int year = date.Year;
        int count = _store.Receipts.Count(r => r.Date.Year == year);
        return $"{count + 1}/{year}";
    }
}
