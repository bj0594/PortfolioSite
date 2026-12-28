using Microsoft.JSInterop;

namespace PortfolioSite.Web.Data;

// Asks the browser once, with isWideScreen in index.html. It uses JavaScript, so it has no .NET test: it is checked by hand.
public class BrowserScreen(IJSRuntime js) : IScreen
{
    public async Task<bool> IsWideAsync() => await js.InvokeAsync<bool>("isWideScreen");

    public Task ScrollToAsync(string id) => Task.CompletedTask;
}
