using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Tests the real profile client against a file the test gives it.
public class ProfileClientTests
{
    private readonly StubHttpMessageHandler _handler = new();
    private readonly ProfileClient _client;

    public ProfileClientTests()
    {
        _client = new ProfileClient(new HttpClient(_handler) { BaseAddress = new Uri("http://site.test/") });
    }

    [Fact]
    public async Task GetProfileAsync_FileHasAProfile_ReadsIt()
    {
        // Arrange
        _handler.Respond("/data/profile.json", """{ "name": "Ada Lovelace", "resumeUrl": "files/resume.pdf" }""");

        // Act
        var profile = await _client.GetProfileAsync();

        // Assert
        Assert.Equal("Ada Lovelace", profile.Name);
        Assert.Equal("files/resume.pdf", profile.ResumeUrl);
    }
}
