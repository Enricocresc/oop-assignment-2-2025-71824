using Xunit;

public class ExamQuestion4Tests
{
    [Fact]
    public void FormatAsFiveDigits_Works()
    {
        Assert.Equal("00042", ExamQuestion_4.FormatAsFiveDigits(42));
        Assert.Equal("12345", ExamQuestion_4.FormatAsFiveDigits(12345));
    }

    [Fact]
    public void FormatPrice_Works()
    {
        var formatted = ExamQuestion_4.FormatPrice(1234.5m);
        Assert.Equal("€1,234.50", formatted);
    }
}

