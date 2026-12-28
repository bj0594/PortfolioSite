using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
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
    public void ProjectsPage_TwoInTheFile_ShowsOneItemEach()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });

        // Act
        var page = Render <ProjectsPage> ();

        // Assert
        Assert.Equal(2, page.FindAll(".project-item").Count);
    }

    [Fact]
    public void ProjectsPage_OneInTheFile_ItemShowsTitleSummaryAndTech()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", Summary = "A library API with loans", Tech = ["C#", "ASP.NET Core"] });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        var item = page.Find(".project-item");
        Assert.Equal("First", item.QuerySelector("h3")!.TextContent);
        Assert.Contains("A library API with loans", item.TextContent);
        Assert.Equal("C# · ASP.NET Core", item.QuerySelector(".project-tech")!.TextContent);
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
        Assert.Equal("images/placeholder.png", page.Find(".project-item img").GetAttribute("src"));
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
        var items = page.FindAll(".project-item");
        Assert.Contains("selected", items[0].ClassList);
        Assert.DoesNotContain("selected", items[1].ClassList);
    }

    [Fact]
    public void ProjectsPage_TwoInTheFile_OnlyTheSelectedShowsButtons()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", RepoUrl = "https://github.com/me/first" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second", RepoUrl = "https://github.com/me/second" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Equal("https://github.com/me/first", Assert.Single(page.FindAll("a.github-link")).GetAttribute("href"));
        Assert.Equal("projects/first", Assert.Single(page.FindAll("a.open-link")).GetAttribute("href"));
    }

    [Fact]
    public void ProjectsPage_ClickSecondItem_SelectsOnlyItAndOpenGoesToItsPage()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();

        // Act
        page.FindAll(".project-item")[1].Click();

        // Assert
        var items = page.FindAll(".project-item");
        Assert.DoesNotContain("selected", items[0].ClassList);
        Assert.Contains("selected", items[1].ClassList);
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
        Assert.Equal("https://me.github.io/first/", page.Find(".project-preview iframe.live-preview").GetAttribute("src"));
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
        Assert.Equal("images/placeholder.png", page.Find(".project-preview img").GetAttribute("src"));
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
        Assert.Empty(page.FindAll(".project-item img"));
    }

    [Fact]
    public void ProjectsPage_NarrowScreenAndDemo_SelectedShowsTheDemoToTapAndALiveDemoButton()
    {
        // Arrange (FakeScreen is narrow unless a test says otherwise)
        _client.Items.Add(new Project { Slug = "first", Title = "First", DemoUrl = "https://me.github.io/first/" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert: the demo is shown, and a tap on it opens it in a new tab, like the button
        Assert.Equal("https://me.github.io/first/", page.Find(".project-item iframe.live-preview").GetAttribute("src"));
        var tap = page.Find(".project-item a.demo-tap");
        Assert.Equal("https://me.github.io/first/", tap.GetAttribute("href"));
        Assert.Equal("_blank", tap.GetAttribute("target"));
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
        Assert.Single(page.FindAll(".project-item"));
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

    [Fact]
    public void ProjectsPage_ProjectWithKind_ItemShowsIt()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First", Kind = "Terminal" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Equal("Terminal", page.Find(".project-item .project-kind").TextContent);
    }

    [Fact]
    public void ProjectsPage_MouseOverSecondItem_SelectsIt()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();

        // Act
        page.FindAll(".project-item")[1].MouseOver();

        // Assert: the project is selected when the mouse has rested on it for a moment
        page.WaitForAssertion(() =>
        {
            Assert.Contains("selected", page.FindAll(".project-item")[1].ClassList);
            Assert.Equal("Second", page.Find(".project-preview h3").TextContent);
        });
    }

    [Fact]
    public void ProjectsPage_FocusSecondItem_SelectsIt()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();

        // Act
        page.FindAll(".project-item")[1].Focus();

        // Assert
        var items = page.FindAll(".project-item");
        Assert.Equal("0", items[1].GetAttribute("tabindex"));
        Assert.Contains("selected", items[1].ClassList);
    }

    [Fact]
    public void ProjectsPage_EnterOnSecondItem_OpensItsPage()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var navigation = Services.GetRequiredService<NavigationManager>();
        var page = Render<ProjectsPage>();

        // Act
        page.FindAll(".project-item")[1].KeyDown(Key.Enter);

        // Assert
        Assert.EndsWith("/projects/second", navigation.Uri);
    }

    [Fact]
    public void ProjectsPage_ProfileWithExperience_ShowsTheExperienceSection()
    {
        // Arrange
        _profiles.Profile = new Profile { Experience = [new Experience { Period = "2026", Title = "Developer student", Place = "Kodehode" }] };

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Single(page.FindAll("#experience"));
    }

    [Fact]
    public void ProjectsPage_ProfileWithGitHub_LinksToMoreProjects()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _profiles.Profile = new Profile { GitHubUrl = "https://github.com/ada" };

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Equal("https://github.com/ada", page.Find("a.more-projects").GetAttribute("href"));
    }

    [Fact]
    public void ProjectsPage_ProfileCannotBeRead_LeavesOutTheLinkToMoreProjects()
    {
        // Arrange
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _profiles.Fail = true;

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        Assert.Empty(page.FindAll("a.more-projects"));
    }

    [Fact]
    public void ProjectsPage_MouseJustPassingOverAnItem_DoesNotSelectItYet()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();

        // Act
        _ = page.FindAll(".project-item")[1].MouseOverAsync(new MouseEventArgs());

        // Assert
        Assert.DoesNotContain("selected", page.FindAll(".project-item")[1].ClassList);
        Assert.Equal("First", page.Find(".project-preview h3").TextContent);
    }

    [Fact]
    public async Task ProjectsPage_MouseLeavesAnItemBeforeTheDelay_KeepsTheSelected()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        _client.Items.Add(new Project { Slug = "second", Title = "Second" });
        var page = Render<ProjectsPage>();
        var second = page.FindAll(".project-item")[1];

        // Act
        _ = second.MouseOverAsync(new MouseEventArgs());
        await second.TriggerEventAsync("onmouseleave", new MouseEventArgs());
        await Task.Delay(400);

        // Assert
        Assert.Equal("First", page.Find(".project-preview h3").TextContent);
    }

    [Fact]
    public void ProjectsPage_WideScreenAndDemo_PreviewHasALiveDemoButton()
    {
        // Arrange
        _screen.IsWide = true;
        _client.Items.Add(new Project { Slug = "first", Title = "First", DemoUrl = "https://me.github.io/first/" });

        // Act
        var page = Render<ProjectsPage>();

        // Assert: the window is small for a bigger app, so the demo can also be opened in its own tab
        var link = page.Find(".project-preview a.live-demo-link");
        Assert.Equal("https://me.github.io/first/", link.GetAttribute("href"));
        Assert.Equal("_blank", link.GetAttribute("target"));
    }

    [Fact]
    public void ProjectsPage_AddressEndsWithProjects_ScrollsThereWhenTheProjectsAreShown()
    {
        // Arrange: someone opens joakimblytt.no/#projects
        _client.Items.Add(new Project { Slug = "first", Title = "First" });
        Services.GetRequiredService<NavigationManager>().NavigateTo("/#projects");

        // Act
        var page = Render<ProjectsPage>();

        // Assert
        page.WaitForAssertion(() => Assert.Equal("projects", _screen.ScrolledTo));
    }
}
