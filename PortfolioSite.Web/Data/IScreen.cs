namespace PortfolioSite.Web.Data;

// Tells whether the window is wide enough for the live preview.
public interface IScreen
{
    Task<bool> IsWideAsync();
}
