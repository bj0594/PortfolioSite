namespace PortfolioSite.Web.Data;

// Tells whether the window is wide enough for the live preview, and scrolls the window to a section.
public interface IScreen
{
    Task<bool> IsWideAsync();

    Task ScrollToAsync(string id);
}
