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

    [Fact]
    public async Task GetProfileAsync_FileIsMissing_ThrowsHttpRequestException()
    {
        // Act and Assert (the stub answers 404 for a path it has no file for)
        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetProfileAsync());
    }

    [Fact]
    public async Task GetProfileAsync_FileIsBroken_ThrowsHttpRequestException()
    {
        // Arrange: a comma too many, as when the profile is changed by hand
        _handler.Respond("/data/profile.json", """{ "name": "Ada Lovelace", }""");

        // Act and Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _client.GetProfileAsync());
    }
}
