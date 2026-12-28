using Microsoft.JSInterop;

namespace PortfolioSite.Web.Data;

// Asks the browser, with isWideScreen and scrollToId in index.html. It uses JavaScript, so it has no .NET test: it is checked by hand.
public class BrowserScreen(IJSRuntime js) : IScreen
{
    public async Task<bool> IsWideAsync() => await js.InvokeAsync<bool>("isWideScreen");

    public async Task ScrollToAsync(string id) => await js.InvokeVoidAsync("scrollToId", id);
}
