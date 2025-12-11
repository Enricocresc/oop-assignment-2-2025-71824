using System;
using System.Globalization;

public static class ExamQuestion_5
{
    public static string FormatDate_DDMMYYYY(DateTime dt)
    {
        return dt.ToString("dd/MM/yyyy");
    }

    public static string GetCurrentTime12Hour()
    {
        return DateTime.Now.ToString("hh:mm tt");
    }

    public static string ParseAndFormatLongDate(string dateString)
    {
        if (!DateTime.TryParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            throw new ArgumentException("Invalid date format. Expected yyyy-MM-dd", nameof(dateString));

        return dt.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
    }

    public static void Run()
    {
        Console.WriteLine(FormatDate_DDMMYYYY(new DateTime(2025, 7, 4)));
        Console.WriteLine(GetCurrentTime12Hour());
        Console.WriteLine(ParseAndFormatLongDate("2025-11-30"));
    }
}
