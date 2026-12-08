using PortfolioSite.Core;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Gives the profile from memory, so the tests need no file.
public class FakeProfileClient : IProfileClient
{
    public Profile Profile { get; set; } = new();

    public Task<Profile> GetProfileAsync() => Task.FromResult(Profile);
}
