using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Data;
using PortfolioSite.Web.Layout;

namespace PortfolioSite.Web.Tests;

// The menu: my name, the links to the sections, and the resume.
public class MainLayoutTests : BunitContext
{
    private readonly FakeProfileClient _profiles = new();

    public MainLayoutTests()
    {
        Services.AddSingleton<IProfileClient>(_profiles);
    }

    [Fact]
    public void MainLayout_WithProfile_NameLinksToTheTop()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace" };

        // Act
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Assert
        var name = layout.Find("a.menu-name");
        Assert.Equal("Ada Lovelace", name.TextContent);
        Assert.Equal("", name.GetAttribute("href"));
    }

    [Fact]
    public void MainLayout_Always_LinksTheProjectsAndContactSections()
    {
        // Act
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Assert
        var links = layout.FindAll("nav a").Select(a => a.GetAttribute("href")).ToList();
        Assert.Contains("#projects", links);
        Assert.Contains("#contact", links);
    }

    [Fact]
    public void MainLayout_WithProfile_ResumeOpensInANewTab()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace", ResumeUrl = "files/resume.pdf" };

        // Act
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Assert
        var resume = layout.Find("a.resume-button");
        Assert.Equal("files/resume.pdf", resume.GetAttribute("href"));
        Assert.Equal("_blank", resume.GetAttribute("target"));
    }
}
