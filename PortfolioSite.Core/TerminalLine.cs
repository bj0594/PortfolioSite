namespace PortfolioSite.Core;

// One line of a run in the terminal: a command (written after "$ ") or what the program wrote.
public record TerminalLine(bool IsCommand, string Text)
{
    public static List<TerminalLine> Parse(string text) => throw new NotImplementedException();
}
