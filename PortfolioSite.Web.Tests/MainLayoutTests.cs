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

    [Fact]
    public void MainLayout_ClickMenuButton_ShowsAndHidesTheLinks()
    {
        // Arrange
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Act and Assert: the first click opens, the second closes
        layout.Find("button.menu-toggle").Click();
        Assert.Contains("open", layout.Find("nav").ClassList);
        layout.Find("button.menu-toggle").Click();
        Assert.DoesNotContain("open", layout.Find("nav").ClassList);
    }

    [Fact]
    public void MainLayout_ProfileCannotBeRead_StillShowsTheLinks()
    {
        // Arrange
        _profiles.Fail = true;

        // Act
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Assert
        var links = layout.FindAll("nav a").Select(a => a.GetAttribute("href")).ToList();
        Assert.Contains("#projects", links);
        Assert.Contains("#contact", links);
        Assert.Empty(layout.FindAll("a.resume-button"));
    }

    [Fact]
    public void MainLayout_WithProfile_LogoShowsOnlyTheInitialsAndLinksToTheTop()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace" };

        // Act
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));

        // Assert
        var logo = layout.Find("a.logo");
        Assert.Equal("", logo.GetAttribute("href"));
        Assert.Equal("al", logo.QuerySelector(".logo-mark")!.TextContent);
        Assert.Equal("Ada Lovelace, to the top", logo.GetAttribute("aria-label"));
        Assert.Null(logo.QuerySelector(".logo-handle"));
    }

    [Fact]
    public void MainLayout_ClickALinkInTheOpenMenu_ClosesTheMenu()
    {
        // Arrange: the menu is open, like on a phone
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));
        layout.Find("button.menu-toggle").Click();

        // Act
        layout.Find("nav a[href='#projects']").Click();

        // Assert
        Assert.DoesNotContain("open", layout.Find("nav").ClassList);
    }

    [Fact]
    public void MainLayout_ClickMenuButton_TellsScreenReadersThatTheMenuIsOpen()
    {
        // Arrange
        var layout = Render<MainLayout>(p => p.Add(l => l.Body, "<p>page</p>"));
        Assert.Equal("false", layout.Find("button.menu-toggle").GetAttribute("aria-expanded"));

        // Act
        layout.Find("button.menu-toggle").Click();

        // Assert
        Assert.Equal("true", layout.Find("button.menu-toggle").GetAttribute("aria-expanded"));
    }
}
