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

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("https://www.linkedin.com/in/me", true)]
    public void HasLinkedIn_DependsOnLinkedInUrl(string? linkedInUrl, bool expected)
    {
        // Arrange
        var profile = new Profile { LinkedInUrl = linkedInUrl };

        // Act and Assert
        Assert.Equal(expected, profile.HasLinkedIn);
    }

    [Theory]
    [InlineData("Joakim Blytt", "jb")]
    [InlineData("Ada", "a")]
    [InlineData("  Ada   Lovelace ", "al")]
    [InlineData("", "")]
    public void Initials_FromName_AreTheFirstLetterOfEachWordInLowerCase(string name, string expected)
    {
        // Arrange
        var profile = new Profile { Name = name };

        // Act and Assert
        Assert.Equal(expected, profile.Initials);
    }

    [Theory]
    [InlineData("Joakim Blytt", "joakim.blytt")]
    [InlineData("Ada Lovelace King", "ada.lovelace.king")]
    [InlineData("  Ada  ", "ada")]
    [InlineData("", "")]
    public void Handle_FromName_IsTheWordsInLowerCaseWithDots(string name, string expected)
    {
        // Arrange
        var profile = new Profile { Name = name };

        // Act and Assert
        Assert.Equal(expected, profile.Handle);
    }
}
