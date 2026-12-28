using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// The tests choose the width. Narrow unless a test says otherwise. ScrolledTo is the section the page scrolled to.
public class FakeScreen : IScreen
{
    public bool IsWide { get; set; }

    public string? ScrolledTo { get; private set; }

    public Task<bool> IsWideAsync() => Task.FromResult(IsWide);

    public Task ScrollToAsync(string id)
    {
        ScrolledTo = id;
        return Task.CompletedTask;
    }
}
