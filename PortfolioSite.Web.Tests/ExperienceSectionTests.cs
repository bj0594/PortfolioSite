using Bunit;
using Microsoft.Extensions.DependencyInjection;
using PortfolioSite.Core;
using PortfolioSite.Web.Components;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Renders ExperienceSection with the fake profile client, so the tests need no file.
public class ExperienceSectionTests : BunitContext
{
    private readonly FakeProfileClient _profiles = new();

    public ExperienceSectionTests()
    {
        Services.AddSingleton<IProfileClient>(_profiles);
    }

    [Fact]
    public void ExperienceSection_WithTwo_ShowsPeriodTitleAndPlaceInOrder()
    {
        // Arrange
        _profiles.Profile = new Profile
        {
            Experience =
            [
                new Experience { Period = "2026 – now", Title = "Developer student", Place = "Kodehode" },
                new Experience { Period = "2018 – 2024", Title = "Service technician", Place = "Eplehuset" },
            ],
        };

        // Act
        var section = Render<ExperienceSection>();

        // Assert
        var items = section.FindAll(".experience li");
        Assert.Equal(2, items.Count);
        Assert.Equal("2026 – now", items[0].QuerySelector(".period")!.TextContent);
        Assert.Equal("Developer student", items[0].QuerySelector(".title")!.TextContent);
        Assert.Equal("Kodehode", items[0].QuerySelector(".place")!.TextContent);
        Assert.Equal("Eplehuset", items[1].QuerySelector(".place")!.TextContent);
    }

    [Fact]
    public void ExperienceSection_NoneInTheProfile_LeavesOutTheSection()
    {
        // Act
        var section = Render<ExperienceSection>();

        // Assert
        Assert.Empty(section.FindAll("#experience"));
    }
}
