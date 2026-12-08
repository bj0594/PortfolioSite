using PortfolioSite.Core;
using System.Net.Http.Json;

namespace PortfolioSite.Web.Data;

public class ProfileClient(HttpClient http) : IProfileClient
{
    public async Task<Profile> GetProfileAsync() =>
        (await http.GetFromJsonAsync<Profile>("data/profile.json"))!;
}
