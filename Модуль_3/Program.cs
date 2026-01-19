using System;

void DrawSquare(int size, char symbol)
{
    if (size <= 0)
    {
        Console.WriteLine("Помилка: розмір квадрата має бути більше 0.");
        return;
    }

    for (int i = 0; i < size; i++)
    {
        Console.WriteLine(new string(symbol, size));
    }
}
try
{
    Console.Write("Введіть розмір сторони квадрата: ");
    int size = int.Parse(Console.ReadLine());

    Console.Write("Введіть символ для малювання: ");
    string input = Console.ReadLine();

    if (string.IsNullOrEmpty(input))
    {
        throw new ArgumentException("Символ не може бути порожнім.");
    }

    char symbol = input[0]; 

    DrawSquare(size, symbol);
}
catch (FormatException)
{
    Console.WriteLine("Помилка: введено некоректне число.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Несподівана помилка: {ex.Message}");
}