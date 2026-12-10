using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Components;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Renders IntroSection with the fake profile client, so the tests need no file.
public class IntroSectionTests : BunitContext
{
    private readonly FakeProfileClient _profiles = new();

    public IntroSectionTests()
    {
        Services.AddSingleton<IProfileClient>(_profiles);
    }

    [Fact]
    public void IntroSection_WithProfile_ShowsNameRoleAndIntro()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace", Role = "Backend developer", Intro = "I like tests." };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Equal("Ada Lovelace", intro.Find("h1").TextContent);
        Assert.Contains("Backend developer", intro.Markup);
        Assert.Contains("I like tests.", intro.Markup);
    }

    [Fact]
    public void IntroSection_WithPhoto_ShowsIt()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace", Photo = "images/me.jpg" };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Equal("images/me.jpg", intro.Find("img").GetAttribute("src"));
    }

    [Fact]
    public void IntroSection_WithoutPhoto_ShowsNoImage()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace" };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Empty(intro.FindAll("img"));
    }

    [Fact]
    public void IntroSection_WithSkills_ShowsOneTagEach()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace", Skills = ["C#", "Docker"] };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Equal(new[] { "C#", "Docker" }, intro.FindAll(".skills li").Select(li => li.TextContent));
    }

    [Fact]
    public void IntroSection_WithHeadline_ShowsIt()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace", Headline = "I write the tests first." };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Equal("I write the tests first.", intro.Find(".headline").TextContent);
    }

    [Fact]
    public void IntroSection_NoHeadline_LeavesItOut()
    {
        // Arrange
        _profiles.Profile = new Profile { Name = "Ada Lovelace" };

        // Act
        var intro = Render<IntroSection>();

        // Assert
        Assert.Empty(intro.FindAll(".headline"));
    }
}
