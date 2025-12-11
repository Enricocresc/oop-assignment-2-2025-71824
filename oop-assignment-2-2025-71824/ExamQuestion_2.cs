using System;

public static class ExamQuestion_2
{
    public static string Divide(int a, int b)
    {
        try
        {
            var result = a / b;
            return result.ToString();
        }
        catch (DivideByZeroException)
        {
            return "Can't be divide by zero.";
        }
    }

    public static string ParseNumber(string input)
    {
        try
        {
            int value = int.Parse(input);
            return value.ToString();
        }
        catch (Exception)
        {
            return "Invalid number entered.";
        }
    }

    public static string RegisterUser(int age)
    {
        try
        {
            if (age < 18)
                throw new ArgumentOutOfRangeException(nameof(age), "User must be at least 18 to register.");

            return "Registration was successful.";
        }
        catch (ArgumentOutOfRangeException)
        {
            return "User must be at least 18 to register.";
        }
    }

    public static void Run()
    {
        Console.WriteLine(Divide(10, 2));
        Console.WriteLine(Divide(10, 0));

        Console.WriteLine(ParseNumber("42"));
        Console.WriteLine(ParseNumber("abc"));

        Console.WriteLine(RegisterUser(25));
        Console.WriteLine(RegisterUser(15));
    }
}

