using System;
using System.Collections.Generic;
using System.Linq;

public static class ExamQuestion_3
{
    public static void PrintProductRatings(IEnumerable<(string Name, List<int> Ratings)> products)
    {
        if (products == null) throw new ArgumentNullException(nameof(products));

        double highestAvg = double.MinValue;
        string topProduct = null;

        foreach (var p in products)
        {
            if (p.Ratings == null || p.Ratings.Count == 0)
            {
                Console.WriteLine($"{p.Name}: No ratings available");
                continue;
            }

            double avg = p.Ratings.Average();
            Console.WriteLine($"{p.Name}: Average Rating = {Math.Round(avg, 1):0.0}");
            if (avg > highestAvg)
            {
                highestAvg = avg;
                topProduct = p.Name;
            }
        }

        if (topProduct != null)
        {
            Console.WriteLine($"The top-rated product is {topProduct} with an average rating of {Math.Round(highestAvg, 1):0.0}");
        }
        else
        {
            Console.WriteLine("No top-rated product (no ratings available).");
        }
    }

    public static void Run()
    {
        var products = new List<(string Name, List<int> Ratings)>
        {
            ("Laptop", new List<int>{5,4,4,5,3}),
            ("Headphones", new List<int>{4,3,5}),
            ("Keyboard", new List<int>{5,5,5,4}),
            ("Mouse", new List<int>{3,3,4}),
            ("Tablet", new List<int>())
        };

        PrintProductRatings(products);

    }
}

