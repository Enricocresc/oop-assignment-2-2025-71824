using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public static class ExamQuestion_1
{
    public static readonly Regex IrishMobileRegex = new Regex(@"^(?:083|085|089)\d{7}$", RegexOptions.Compiled);

    public static bool IsValidIrishMobile(string input)
    {
        if (string.IsNullOrEmpty(input)) return false;
        return IrishMobileRegex.IsMatch(input);
    }

    public static double GetDiscountPercentage(string membership)
    {
        if (string.IsNullOrWhiteSpace(membership))
            return 0.0;

        var normalized = membership.Trim().ToLowerInvariant();

        var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "none", 0.0 },
            { "silver", 5.0 },
            { "gold", 10.0 },
            { "platinum", 15.0 }
        };

        if (map.TryGetValue(normalized, out var discount))
            return discount;

        return 0.0;
    }

    public static void Run()
    {
        Console.WriteLine("Q1.A – Regex samples:");
        var samples = new[] { "0831234567", "0899988776", "0812345678", "083 1234567", "08312345678" };
        foreach (var s in samples)
        {
            Console.WriteLine($"{s} => {IsValidIrishMobile(s)}");
        }

        Console.WriteLine("\nQ1.B – Discounts samples:");
        var levels = new[] { "None", "Silver", "Gold", "Platinum", "unknown" };
        foreach (var l in levels)
        {
            Console.WriteLine($"{l} => {GetDiscountPercentage(l)}%");
        }
    }
}
