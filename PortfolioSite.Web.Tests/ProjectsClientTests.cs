using PortfolioSite.Core;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Tests the real client against a file the test gives it.
public class ProjectClientTests
{
    private readonly StubHttpMessageHandler _handler = new();
    private readonly ProjectsClient _client;

    public ProjectClientTests()
    {
        _client = new ProjectsClient(new HttpClient(_handler) { BaseAddress = new Uri("http://site.test/") });
    }

    [Fact]
    public async Task GetProjectsAsync_FileHasTwo_ReturnsBothInOrder()
    {
        // Arrange
        _handler.Respond("/data/projects.json", """[{ "slug": "first" }, { "slug": "second" }]""");

        // Act
        var result = await _client.GetProjectsAsync();

        // Assert
        Assert.Equal(new[] { "first", "second" }, result.Select(p => p.Slug));
    }

    [Fact]
    public async Task GetProjectsAsync_FileIsMissing_ThrowsHttpRequestException()
    {
        // Act and Assert (the stub answers 404 for a path it has no file for)
        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetProjectsAsync());
    }

    [Fact]
    public async Task GetProjectsAsync_FileIsBroken_ThrowsHttpRequestException()
    {
        // Arrange: a comma too many, as when a project is added by hand
        _handler.Respond("/data/projects.json", """[{ "slug": "first" },]""");

        // Act and Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetProjectsAsync());
    }

    [Fact]
    public async Task GetTerminalAsync_FileWithACommandAndOutput_ReturnsTheLines()
    {
        // Arrange
        _handler.Respond("/data/terminal/first.txt", "$ dotnet run\nHello\n");

        // Act
        var result = await _client.GetTerminalAsync("data/terminal/first.txt");

        // Assert
        Assert.Equal(new[] { new TerminalLine(true, "dotnet run"), new TerminalLine(false, "Hello") }, result);
    }
}
