using Xunit;
using System;

public class ExamQuestion5Tests
{
    [Fact]
    public void FormatDate_DDMMYYYY_Works()
    {
        var dt = new DateTime(2025, 7, 4);
        Assert.Equal("04/07/2025", ExamQuestion_5.FormatDate_DDMMYYYY(dt));
    }

    [Fact]
    public void GetCurrentTime12Hour_ReturnsNonEmpty()
    {
        var s = ExamQuestion_5.GetCurrentTime12Hour();
        Assert.False(string.IsNullOrWhiteSpace(s));
        Assert.True(s.EndsWith("AM") || s.EndsWith("PM"));
    }

    [Fact]
    public void ParseAndFormatLongDate_Works()
    {
        var outp = ExamQuestion_5.ParseAndFormatLongDate("2025-11-30");
        Assert.Equal("Sunday, 30 November 2025", outp);
    }

}
