using System;
using System.Globalization;

NumberBaseConverter converter = new NumberBaseConverter();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Калькулятор систем числення ===");
    Console.WriteLine("1. З десяткової у двійкову");
    Console.WriteLine("2. З десяткової у вісімкову");
    Console.WriteLine("3. З десяткової у шістнадцяткову");
    Console.WriteLine("4. З двійкової у десяткову");
    Console.WriteLine("5. З вісімкової у десяткову");
    Console.WriteLine("6. З шістнадцяткової у десяткову");
    Console.WriteLine("0. Вихід");
    Console.Write("\nВаш вибір: ");

    string? choice = Console.ReadLine();
    if (choice == "0") break;

    try
    {
        Console.Write("Введіть число у вихідній системі: ");
        string input = Console.ReadLine() ?? "";

        string result = choice switch
        {
            "1" => converter.ConvertFromDecimal(input, 2),
            "2" => converter.ConvertFromDecimal(input, 8),
            "3" => converter.ConvertFromDecimal(input, 16),
            "4" => converter.ConvertToDecimal(input, 2),
            "5" => converter.ConvertToDecimal(input, 8),
            "6" => converter.ConvertToDecimal(input, 16),
            _ => throw new ArgumentException("Невірний вибір. Спробуйте ще раз.") 
        };

        Console.WriteLine($"Результат: {result}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }

    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
    Console.ReadKey();
}

class NumberBaseConverter
{
    public string ConvertFromDecimal(string input, int toBase)
    {
        if (!int.TryParse(input, out int number))
            throw new FormatException("Неправильний формат десяткового числа.");

        return toBase switch
        {
            2 => Convert.ToString(number, 2),
            8 => Convert.ToString(number, 8),
            16 => Convert.ToString(number, 16).ToUpper(),
            _ => throw new ArgumentException("Підтримується лише основа 2, 8 або 16.")
        };
    }

    public string ConvertToDecimal(string input, int fromBase)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new FormatException("Вхідне значення не може бути порожнім.");

        try
        {
            int result = Convert.ToInt32(input, fromBase);
            return result.ToString();
        }
        catch (FormatException)
        {
            throw new FormatException($"Недопустимі символи для системи з основою {fromBase}.");
        }
        catch (OverflowException)
        {
            throw new OverflowException("Число виходить за межі типу int.");
        }
    }
}