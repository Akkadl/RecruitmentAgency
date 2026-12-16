using System.Globalization;
using RecruitmentAgency.Models;

namespace RecruitmentAgency.UI;

public static class ConsoleHelper
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadString(prompt);
            if (int.TryParse(text, out int value))
            {
                return value;
            }
            Console.WriteLine("Введите целое число.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string text = ReadString(prompt);
            if (TryParseDecimal(text, out decimal value))
            {
                return value;
            }
            Console.WriteLine("Введите число.");
        }
    }

    public static decimal? ReadOptionalDecimal(string prompt)
    {
        while (true)
        {
            string text = ReadString(prompt);
            if (text.Length == 0)
            {
                return null;
            }
            if (TryParseDecimal(text, out decimal value))
            {
                return value;
            }
            Console.WriteLine("Введите число или нажмите Enter.");
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            string text = ReadString(prompt);
            if (TryParseDate(text, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Введите дату в формате дд.мм.гггг.");
        }
    }

    public static DateTime ReadDateOrToday(string prompt)
    {
        while (true)
        {
            string text = ReadString(prompt);
            if (text.Length == 0)
            {
                return DateTime.Today;
            }
            if (TryParseDate(text, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Введите дату в формате дд.мм.гггг или нажмите Enter.");
        }
    }

    public static Gender ReadGender()
    {
        while (true)
        {
            int choice = ReadInt("Пол (1 - мужской, 2 - женский): ");
            if (choice == 1)
            {
                return Gender.Male;
            }
            if (choice == 2)
            {
                return Gender.Female;
            }
            Console.WriteLine("Выберите 1 или 2.");
        }
    }

    public static Gender? ReadOptionalGender()
    {
        while (true)
        {
            int choice = ReadInt("Требуемый пол (0 - не важен, 1 - мужской, 2 - женский): ");
            if (choice == 0)
            {
                return null;
            }
            if (choice == 1)
            {
                return Gender.Male;
            }
            if (choice == 2)
            {
                return Gender.Female;
            }
            Console.WriteLine("Выберите 0, 1 или 2.");
        }
    }

    public static Education ReadEducation()
    {
        while (true)
        {
            int choice = ReadInt("Образование (1 - среднее, 2 - среднее специальное, 3 - высшее): ");
            if (choice == 1)
            {
                return Education.Secondary;
            }
            if (choice == 2)
            {
                return Education.SecondaryVocational;
            }
            if (choice == 3)
            {
                return Education.Higher;
            }
            Console.WriteLine("Выберите 1, 2 или 3.");
        }
    }

    public static Education? ReadOptionalEducation()
    {
        while (true)
        {
            int choice = ReadInt("Минимальное образование (0 - любое, 1 - среднее, 2 - среднее специальное, 3 - высшее): ");
            if (choice == 0)
            {
                return null;
            }
            if (choice == 1)
            {
                return Education.Secondary;
            }
            if (choice == 2)
            {
                return Education.SecondaryVocational;
            }
            if (choice == 3)
            {
                return Education.Higher;
            }
            Console.WriteLine("Выберите 0, 1, 2 или 3.");
        }
    }

    public static bool Confirm(string question)
    {
        return ReadInt(question + " (1 - да, 0 - нет): ") == 1;
    }

    public static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка ввода: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Операция невозможна: {ex.Message}");
        }
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        return decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number,
            CultureInfo.InvariantCulture, out value);
    }

    private static bool TryParseDate(string text, out DateTime date)
    {
        return DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);
    }
}