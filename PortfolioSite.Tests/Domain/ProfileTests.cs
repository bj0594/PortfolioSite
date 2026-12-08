using PortfolioSite.Core;

namespace PortfolioSite.Tests;

public class ProfileTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("images/me.jpg", true)]
    public void HasPhoto_DependsOnPhoto(string? photo, bool expected)
    {
        // Arrange
        var profile = new Profile { Photo = photo };

        // Act and Assert
        Assert.Equal(expected, profile.HasPhoto);
    }
}
