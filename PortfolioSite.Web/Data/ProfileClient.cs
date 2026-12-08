using PortfolioSite.Core;

namespace PortfolioSite.Web.Data;

public class ProfileClient(HttpClient http) : IProfileClient
{
    public Task<Profile> GetProfileAsync() => throw new NotImplementedException();
}
