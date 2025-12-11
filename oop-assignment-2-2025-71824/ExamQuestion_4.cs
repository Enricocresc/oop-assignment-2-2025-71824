using System;
using System.Globalization;

public static class ExamQuestion_4
{
    public static string FormatAsFiveDigits(int number)
    {
        return number.ToString("D5");
    }

    public static string FormatPrice(decimal price)
    {
        var culture = CultureInfo.GetCultureInfo("en-IE");
        return price.ToString("C2", culture);
    }

    public static void Run()
    {
        Console.WriteLine(FormatAsFiveDigits(42)); // 00042
        Console.WriteLine(FormatPrice(1234.5m)); // €1,234.50
    }
}

