using PortfolioSite.Web.Data;

namespace PortfolioSite.Web.Tests;

// The tests choose the width. Narrow unless a test says otherwise.
public class FakeScreen : IScreen
{
    public bool IsWide { get; set; }

    public Task<bool> IsWideAsync() => Task.FromResult(IsWide);
}
