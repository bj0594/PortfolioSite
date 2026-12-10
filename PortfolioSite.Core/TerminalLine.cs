namespace PortfolioSite.Core;

// One line of a run in the terminal: a command (written after "$ ") or what the program wrote.
public record TerminalLine(bool IsCommand, string Text)
{
    public static List<TerminalLine> Parse(string text) =>
        text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n')
            .Select(line => line.StartsWith("$ ") ? new TerminalLine(true, line[2..]) : new TerminalLine(false, line))
            .ToList();
}
