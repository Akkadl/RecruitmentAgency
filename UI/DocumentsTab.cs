using RecruitmentAgency.Data;
using RecruitmentAgency.Models;
using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Вкладка "Документы": список согласованных предложений-заявок.
public class DocumentsTab : BaseTab
{
    private readonly DocumentService _documents;
    private readonly ComboBox _employerCombo;
    private readonly TextBox _textBox;
    // Работодатели в том же порядке, что и пункты списка (кроме первого пункта "Все")
    private List<Employer> _employers = new List<Employer>();

    public DocumentsTab(DataStore store, DocumentService documents) : base("Документы", store)
    {
        _documents = documents;

        Ui.AddLabel(this, "Работодатель:", 10, 10, 100);
        _employerCombo = Ui.AddCombo(this, 115, 10, 300, new string[] { "Все работодатели" });
        Ui.AddButton(this, "Сформировать список", 430, 8, 180, BuildClick);
        Ui.AddButton(this, "Сохранить в файл", 620, 8, 160, SaveClick);

        _textBox = new TextBox();
        _textBox.Multiline = true;
        _textBox.ReadOnly = true;
        _textBox.ScrollBars = ScrollBars.Vertical;
        _textBox.Location = new Point(10, 50);
        _textBox.Size = new Size(950, 520);
        Controls.Add(_textBox);
    }

    // Заново заполняет список работодателей.
    public override void LoadData()
    {
        _employers = _store.Employers.ToList();

        _employerCombo.Items.Clear();
        _employerCombo.Items.Add("Все работодатели");
        foreach (Employer employer in _employers)
        {
            _employerCombo.Items.Add(employer.Name);
        }
        _employerCombo.SelectedIndex = 0;
    }

    private void BuildClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            // Пункт 0 - все работодатели (null), остальные - по порядку списка
            Employer? employer = null;
            if (_employerCombo.SelectedIndex > 0)
            {
                employer = _employers[_employerCombo.SelectedIndex - 1];
            }

            string text = _documents.BuildAgreedList(employer);
            _textBox.Text = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        });
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            if (_textBox.Text == "")
            {
                throw new InvalidOperationException("Сначала сформируйте список.");
            }
            string path = _documents.SaveToFile("Список согласованных предложений.txt", _textBox.Text);
            Ui.ShowInfo("Сохранено: " + path);
        });
    }
}
