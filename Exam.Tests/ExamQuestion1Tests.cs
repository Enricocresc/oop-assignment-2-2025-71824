using Xunit;

public class ExamQuestion1Tests
{
    [Theory]
    [InlineData("0831234567", true)]
    [InlineData("0859876543", true)]
    [InlineData("0891122334", true)]
    [InlineData("0899988776", true)]
    [InlineData("0812345678", false)]
    [InlineData("083 1234567", false)]
    [InlineData("08312345678", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IrishMobileRegex_Works(string input, bool expected)
    {
        var result = ExamQuestion_1.IsValidIrishMobile(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("None", 0.0)]
    [InlineData("Silver", 5.0)]
    [InlineData("Gold", 10.0)]
    [InlineData("Platinum", 15.0)]
    [InlineData("Unknown", 0.0)]
    [InlineData("", 0.0)]
    public void GetDiscountPercentage_Works(string membership, double expected)
    {
        var result = ExamQuestion_1.GetDiscountPercentage(membership);
        Assert.Equal(expected, result);
    }
}
