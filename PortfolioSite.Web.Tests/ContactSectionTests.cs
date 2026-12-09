using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Components;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Renders ContactSection with the fake profile client, so the tests need no file.
public class ContactSectionTests : BunitContext
{
    private readonly FakeProfileClient _profiles = new();

    public ContactSectionTests()
    {
        Services.AddSingleton<IProfileClient>(_profiles);
    }

    [Fact]
    public void ContactSection_WithProfile_LinksEmailLinkedInAndGitHub()
    {
        // Arrange
        _profiles.Profile = new Profile { Email = "ada@example.com", LinkedInUrl = "https://www.linkedin.com/in/ada", GitHubUrl = "https://github.com/ada" };

        // Act
        var contact = Render<ContactSection>();

        // Assert
        Assert.Equal("mailto:ada@example.com", contact.Find("a.email-link").GetAttribute("href"));
        Assert.Equal("https://www.linkedin.com/in/ada", contact.Find("a.linkedin-link").GetAttribute("href"));
        Assert.Equal("https://github.com/ada", contact.Find("a.github-profile-link").GetAttribute("href"));
    }

    [Fact]
    public void ContactSection_WithoutLinkedIn_LeavesOutLinkedIn()
    {
        // Arrange
        _profiles.Profile = new Profile { Email = "ada@example.com", LinkedInUrl = null, GitHubUrl = "https://github.com/ada" };

        // Act
        var contact = Render<ContactSection>();

        // Assert
        Assert.Empty(contact.FindAll("a.linkedin-link"));
        Assert.Single(contact.FindAll("a.email-link"));
        Assert.Single(contact.FindAll("a.github-profile-link"));
    }
}
