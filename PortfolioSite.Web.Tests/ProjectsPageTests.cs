using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Data;
using PortfolioSite.Web.Pages;

namespace PortfolioSite.Web.Tests;

// Renders ProjectsPage with the fake client, so the tests need no file.
public class ProjectsPageTests : BunitContext
{
    private readonly FakeProjectsClient _client = new ();
    private readonly FakeProfileClient _profiles = new();
    private readonly FakeScreen _screen = new();

    public ProjectsPageTests()
    {
        Services.AddSingleton<IProjectsClient>(_client);
        Services.AddSingleton<IProfileClient>(_profiles);
        Services.AddSingleton<IScreen>(_screen);
    }

    [Fact]
    public void ProjectsPage_TwoInTheFile_ShowsOneCardEach()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });

        // Act
        var page = Render <ProjectsPage> ();

        // Assert
        Assert.Equal(2, page.FindAll(".project-card").Count);
    }

    [Fact]
    public void ProjectsPage_OneInTheFile_CardShowsTitleAndAboutShowsSummaryAndTech()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", Summary = "A library API with loans", Tech = ["C#", "ASP.NET Core"] });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        var card = page.Find(".project-card");
        Assert.DoesNotContain("C#, ASP.NET Core", card.TextContent);
        Assert.Equal("First", card.QuerySelector("h3")!.TextContent);
        Assert.Contains("A library API with loans", page.Find(".project-about").TextContent);
        Assert.Contains("C#, ASP.NET Core", page.Find(".project-about").TextContent);
    }

    [Fact]
    public void ProjectsPage_EmptyFile_ShowsNoneYet()
    {
        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Contains("No projects yet", page.Markup);
    }

    [Fact]
    public void ProjectsPage_FileCannotBeRead_ShowsCouldNotLoad()
    {
        // Arrange
        _client.Fail = true;

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Contains("Could not load projects", page.Markup);
    }

    [Fact]
    public void ProjectsPage_NoImage_ShowsThePlaceholder()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Equal("images/placeholder.png", page.Find(".project-card img").GetAttribute("src"));
    }

    [Fact]
    public void ProjectsPage_Always_ShowsTheIntro()
    {
        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Single(page.FindAll(".intro"));
    }

    [Fact]
    public void ProjectsPage_TwoInTheFile_FirstIsSelected()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        var cards = page.FindAll(".project-card");
        Assert.Contains("selected", cards[0].ClassList);
        Assert.DoesNotContain("selected", cards[1].ClassList);
    }

    [Fact]
    public void ProjectsPage_TwoInTheFile_OnlyTheSelectedShowsAboutAndButtons()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", RepoUrl = "https://github.com/me/first" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second", RepoUrl = "https://github.com/me/second" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Single(page.FindAll(".project-about"));
        Assert.Equal("https://github.com/me/first", Assert.Single(page.FindAll("a.github-link")).GetAttribute("href"));
        Assert.Equal("projects/first", Assert.Single(page.FindAll("a.open-link")).GetAttribute("href"));
    }

    [Fact]
    public void ProjectsPage_ClickSecondCard_SelectsOnlyItAndOpenGoesToItsPage()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();

        // Act
        page.FindAll(".project-card")[1].Click();

        // Assert
        var cards = page.FindAll(".project-card");
        Assert.DoesNotContain("selected", cards[0].ClassList);
        Assert.Contains("selected", cards[1].ClassList);
        Assert.Equal("projects/second", Assert.Single(page.FindAll("a.open-link")).GetAttribute("href"));
    }

    [Fact]
    public void ProjectsPage_WideScreenAndDemo_SelectedShowsTheLivePreview()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First", DemoUrl = "https://me.github.io/first/" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Equal("https://me.github.io/first/", page.Find(".project-card iframe.live-preview").GetAttribute("src"));
    }

    [Fact]
    public void ProjectsPage_WideScreenWithoutDemo_ShowsTheImage()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Empty(page.FindAll("iframe"));
        Assert.Equal("images/placeholder.png", page.Find(".project-card img").GetAttribute("src"));
    }

    [Fact]
    public void ProjectsPage_WideScreen_OnlyTheSelectedShowsTheLivePreview()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First", DemoUrl = "https://me.github.io/first/" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second", DemoUrl = "https://me.github.io/second/" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Single(page.FindAll("iframe"));
        Assert.NotNull(page.FindAll(".project-card")[1].QuerySelector("img"));
    }

    [Fact]
    public void ProjectsPage_NarrowScreenAndDemo_SelectedShowsTheImageAndALiveDemoButton()
    {
        // Arrange (FakeScreen is narrow unless a test says otherwise)
        _client.Items.Add(new Project { Slug = "first", Title = "First", DemoUrl = "https://me.github.io/first/" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Empty(page.FindAll("iframe"));
        Assert.Equal("https://me.github.io/first/", page.Find("a.live-demo-link").GetAttribute("href"));
    }

    [Fact]
    public void ProjectsPage_Always_ShowsTheContactSection()
    {
        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Single(page.FindAll("#contact"));
    }

    [Fact]
    public void ProjectsPage_ProfileCannotBeRead_LeavesOutIntroAndContactAndShowsTheProjects()
    {
        // Arrange
        _profiles.Fail = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Empty(page.FindAll(".intro"));
        Assert.Empty(page.FindAll("#contact"));
        Assert.Single(page.FindAll(".project-card"));
    }

    [Fact]
    public void ProjectsPage_TwoInTheFile_SummaryIsInTheAboutOfTheSelectedAndInTheCardOfTheOther()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", Summary = "The first summary" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second", Summary = "The second summary" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        var cards = page.FindAll(".project-card");
        Assert.DoesNotContain("The first summary", cards[0].TextContent);
        Assert.Contains("The first summary", page.Find(".project-about").TextContent);
        Assert.Contains("The second summary", cards[1].TextContent);
    }

    [Fact]
    public void ProjectsPage_WideScreen_ListShowsEachSummaryAndThePreviewWindowShowsTheSelected()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First", Summary = "The first summary" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second", Summary = "The second summary" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        var items = page.FindAll(".project-item");
        Assert.Equal(2, items.Count);
        Assert.Contains("The first summary", items[0].TextContent);
        Assert.Contains("The second summary", items[1].TextContent);
        var preview = page.Find(".project-preview");
        Assert.Equal("First", preview.QuerySelector("h3")!.TextContent);
        Assert.Equal("projects/first", preview.QuerySelector("a.open-link")!.GetAttribute("href"));
    }
}
