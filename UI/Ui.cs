using System.Globalization;

namespace RecruitmentAgency.UI;

// Вспомогательные методы: создание элементов окна и чтение значений из полей ввода.
public static class Ui
{
    // Создаёт подпись. x и y - координаты левого верхнего угла на родительском элементе.
    public static Label AddLabel(Control parent, string text, int x, int y, int width = 180)
    {
        Label label = new Label();
        label.Text = text;
        label.Location = new Point(x, y + 3);
        label.Size = new Size(width, 20);
        parent.Controls.Add(label);
        return label;
    }

    // Создаёт поле ввода.
    public static TextBox AddBox(Control parent, int x, int y, int width = 200)
    {
        TextBox box = new TextBox();
        box.Location = new Point(x, y);
        box.Size = new Size(width, 23);
        parent.Controls.Add(box);
        return box;
    }

    // Создаёт кнопку и привязывает к ней обработчик нажатия.
    public static Button AddButton(Control parent, string text, int x, int y, int width, EventHandler onClick)
    {
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, 28);
        button.Click += onClick;
        parent.Controls.Add(button);
        return button;
    }

    // Создаёт выпадающий список, из которого можно только выбрать (вводить свой текст нельзя).
    public static ComboBox AddCombo(Control parent, int x, int y, int width, string[] items)
    {
        ComboBox combo = new ComboBox();
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Location = new Point(x, y);
        combo.Size = new Size(width, 23);
        foreach (string item in items)
        {
            combo.Items.Add(item);
        }
        combo.SelectedIndex = 0;
        parent.Controls.Add(combo);
        return combo;
    }

    // Создаёт таблицу только для просмотра: выбирается строка целиком, колонки делят ширину поровну.
    public static DataGridView AddGrid(Control parent, int x, int y, int width, int height)
    {
        DataGridView grid = new DataGridView();
        grid.Location = new Point(x, y);
        grid.Size = new Size(width, height);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        parent.Controls.Add(grid);
        return grid;
    }

    // Возвращает номер (Id) выбранной строки. Номер всегда лежит в первой колонке таблицы.
    public static int SelectedId(DataGridView grid)
    {
        if (grid.CurrentRow == null)
        {
            throw new ArgumentException("Выберите строку в таблице.");
        }
        return Convert.ToInt32(grid.CurrentRow.Cells[0].Value);
    }

    // Читает целое число из поля. Если введено не число - сообщение об ошибке с названием поля.
    public static int ToInt(TextBox box, string fieldName)
    {
        if (!int.TryParse(box.Text.Trim(), out int value))
        {
            throw new ArgumentException($"Поле «{fieldName}» должно быть целым числом.");
        }
        return value;
    }

    // Читает число с дробной частью (подходит и запятая, и точка).
    public static decimal ToDecimal(TextBox box, string fieldName)
    {
        string text = box.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        {
            throw new ArgumentException($"Поле «{fieldName}» должно быть числом.");
        }
        return value;
    }

    // Читает дату в формате дд.мм.гггг.
    public static DateTime ToDate(TextBox box, string fieldName)
    {
        if (!DateTime.TryParseExact(box.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
        {
            throw new ArgumentException($"Поле «{fieldName}»: введите дату в формате дд.мм.гггг.");
        }
        return date;
    }

    // Читает дату; если поле пустое, берётся сегодняшняя дата.
    public static DateTime ToDateOrToday(TextBox box, string fieldName)
    {
        if (box.Text.Trim() == "")
        {
            return DateTime.Today;
        }
        return ToDate(box, fieldName);
    }

    // Выполняет действие кнопки. Ошибки проверки данных показываются в окне сообщения,
    // программа при этом не закрывается.
    public static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
        }
    }

    public static void ShowError(string message)
    {
        MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void ShowInfo(string message)
    {
        MessageBox.Show(message, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Задаёт вопрос с кнопками "Да" и "Нет". Возвращает true, если нажато "Да".
    public static bool Confirm(string question)
    {
        DialogResult result = MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return result == DialogResult.Yes;
    }
}
