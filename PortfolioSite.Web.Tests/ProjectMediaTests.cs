using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Components;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// The picture of a project: the live demo, a run in the terminal, or the image.
public class ProjectMediaTests : BunitContext
{
    private readonly FakeProjectsClient _client = new();

    public ProjectMediaTests()
    {
        Services.AddSingleton<IProjectsClient>(_client);
    }

    [Fact]
    public void ProjectMedia_TerminalRun_ShowsEachLineWithTheCommandsMarked()
    {
        // Arrange
        _client.Terminals["data/terminal/first.txt"] = [new TerminalLine(true, "dotnet run"), new TerminalLine(false, "Hello")];
        var project = new Project { Slug = "first", Title = "First", Terminal = "data/terminal/first.txt" };

        // Act
        var media = Render<ProjectMedia>(parameters => parameters.Add(m => m.Project, project));

        // Assert
        var lines = media.FindAll(".terminal-demo .line");
        Assert.Equal(new[] { "dotnet run", "Hello" }, lines.Select(line => line.TextContent));
        Assert.Contains("command", lines[0].ClassList);
        Assert.DoesNotContain("command", lines[1].ClassList);
    }

    [Fact]
    public void ProjectMedia_TerminalFileMissing_ShowsTheImage()
    {
        // Arrange
        var project = new Project { Slug = "first", Title = "First", Terminal = "data/terminal/missing.txt" };

        // Act
        var media = Render<ProjectMedia>(parameters => parameters.Add(m => m.Project, project));

        // Assert
        Assert.Empty(media.FindAll(".terminal-demo"));
        Assert.Equal("images/placeholder.png", media.Find("img").GetAttribute("src"));
    }
}
