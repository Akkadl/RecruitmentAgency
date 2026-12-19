using RecruitmentAgency.Services;

namespace RecruitmentAgency.UI;

// Окно для показа готового документа (квитанция, резюме) с кнопкой сохранения в файл.
public class TextForm : Form
{
    private readonly DocumentService _documents;
    private readonly string _fileName;
    private readonly TextBox _textBox;

    public TextForm(string title, string text, DocumentService documents, string fileName)
    {
        _documents = documents;
        _fileName = fileName;

        Text = title;
        ClientSize = new Size(620, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        _textBox = new TextBox();
        _textBox.Multiline = true;
        _textBox.ReadOnly = true;
        _textBox.ScrollBars = ScrollBars.Vertical;
        _textBox.Location = new Point(10, 10);
        _textBox.Size = new Size(600, 380);
        // В текстовом поле перенос строки - это "\r\n"
        _textBox.Text = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        Controls.Add(_textBox);

        Ui.AddButton(this, "Сохранить в файл", 10, 400, 160, SaveClick);
        Ui.AddButton(this, "Закрыть", 510, 400, 100, CloseClick);
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        Ui.Run(() =>
        {
            string path = _documents.SaveToFile(_fileName, _textBox.Text);
            Ui.ShowInfo("Сохранено: " + path);
        });
    }

    private void CloseClick(object? sender, EventArgs e)
    {
        Close();
    }
}
