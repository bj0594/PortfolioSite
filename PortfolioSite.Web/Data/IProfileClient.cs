using PortfolioSite.Core;

namespace PortfolioSite.Web.Data;

public interface IProfileClient
{
    Task<Profile> GetProfileAsync();
}
