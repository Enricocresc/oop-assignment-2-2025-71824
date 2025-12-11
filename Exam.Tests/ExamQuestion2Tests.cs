using Xunit;

public class ExamQuestion2Tests
{
    [Fact]
    public void Divide_ReturnsResultOrMessage()
    {
        Assert.Equal("5", ExamQuestion_2.Divide(10, 2));
        Assert.Equal("Cannot divide by zero.", ExamQuestion_2.Divide(10, 0));
    }

    [Fact]
    public void ParseNumber_ReturnsParsedOrInvalidMessage()
    {
        Assert.Equal("123", ExamQuestion_2.ParseNumber("123"));
        Assert.Equal("Invalid number entered.", ExamQuestion_2.ParseNumber("abc"));
    }

    [Fact]
    public void RegisterUser_ReturnsMessages()
    {
        Assert.Equal("Registration successful.", ExamQuestion_2.RegisterUser(25));
        Assert.Equal("User must be at least 18 to register.", ExamQuestion_2.RegisterUser(15));
    }
}


