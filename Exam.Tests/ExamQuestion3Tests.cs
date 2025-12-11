using Xunit;
using System.Collections.Generic;
using System;
using System.IO;

public class ExamQuestion3Tests
{
    [Fact]
    public void PrintProductRatings_PrintsAveragesAndTopProduct()
    {
        var products = new List<(string Name, List<int> Ratings)>
        {
            ("Laptop", new List<int>{5,4,4,5,3}),
            ("Headphones", new List<int>{4,3,5}),
            ("Keyboard", new List<int>{5,5,5,4}),
            ("Mouse", new List<int>{3,3,4}),
            ("Empty", new List<int>())
        };

        using (var sw = new StringWriter())
        {
            Console.SetOut(sw);
            ExamQuestion_3.PrintProductRatings(products);
            var output = sw.ToString();

            Assert.Contains("Laptop: Average Rating = 4.2", output);
            Assert.Contains("Keyboard: Average Rating = 4.8", output);
            Assert.Contains("Empty: No ratings available", output);
            Assert.Contains("The top-rated product is Keyboard with an average rating of 4.8", output);
        }
    }
}

