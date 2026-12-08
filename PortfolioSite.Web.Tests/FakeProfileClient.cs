using PortfolioSite.Core;
using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// Gives the profile from memory, so the tests need no file. Fail = true acts like a missing or broken file.
public class FakeProfileClient : IProfileClient
{
    public Profile Profile { get; set; } = new();
    public bool Fail { get; set; }

    public Task<Profile> GetProfileAsync() =>
        Fail ? throw new HttpRequestException("Could not load") : Task.FromResult(Profile);
}
