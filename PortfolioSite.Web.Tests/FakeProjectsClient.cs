using PortfolioSite.Core;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Keeps the projects in memory, so the page tests need no file.
public class FakeProjectsClient : IProjectsClient
{
    public List<Project> Items { get; } = [];
    public bool Fail { get; set; }

    public Task<List<Project>> GetProjectsAsync() =>
        Fail ? throw new HttpRequestException("Could not load") : Task.FromResult(Items.ToList());

    // The runs in the terminal, by path. A path that is not here acts like a missing file.
    public Dictionary<string, List<TerminalLine>> Terminals { get; } = new();

    public Task<List<TerminalLine>> GetTerminalAsync(string path) =>
        Terminals.TryGetValue(path, out var lines) ? Task.FromResult(lines) : throw new HttpRequestException("No file: " + path);
}
