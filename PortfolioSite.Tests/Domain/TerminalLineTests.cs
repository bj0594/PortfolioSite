using PortfolioSite.Core;

namespace PortfolioSite.Tests;

public class TerminalLineTests
{
    [Theory]
    [InlineData("$ dotnet run", true, "dotnet run")]
    [InlineData("Select an operation: 3", false, "Select an operation: 3")]
    [InlineData("   ASYNC DRONE DASH", false, "   ASYNC DRONE DASH")]
    public void Parse_OneLine_IsACommandOnlyAfterTheDollarSign(string line, bool isCommand, string text)
    {
        // Act
        var result = Assert.Single(TerminalLine.Parse(line));

        // Assert
        Assert.Equal(new TerminalLine(isCommand, text), result);
    }

    [Fact]
    public void Parse_WindowsLineEndingsAndANewLineLast_GivesOneLinePerLine()
    {
        // Act
        var result = TerminalLine.Parse("$ dotnet run\r\nHello\r\n");

        // Assert
        Assert.Equal(new[] { new TerminalLine(true, "dotnet run"), new TerminalLine(false, "Hello") }, result);
    }
}
