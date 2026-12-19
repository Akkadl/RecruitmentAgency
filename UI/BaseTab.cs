using RecruitmentAgency.Data;

namespace RecruitmentAgency.UI;

// Базовый класс для всех вкладок главного окна.
// Каждая вкладка умеет заново загрузить свои данные из хранилища (метод LoadData).
public abstract class BaseTab : TabPage
{
    protected readonly DataStore _store;

    protected BaseTab(string title, DataStore store)
    {
        Text = title;
        _store = store;
    }

    // Обновляет таблицы вкладки. Каждая вкладка реализует его по-своему.
    public abstract void LoadData();
}
