using PortfolioSite.Core;
using System.Net.Http.Json;
using System.Text.Json;

namespace PortfolioSite.Web.Data;

public class ProfileClient(HttpClient http) : IProfileClient
{
    // A broken file is turned into HttpRequestException, like a missing one, so the pages only catch one kind of error.
    public async Task<Profile> GetProfileAsync()
    {
        try
        {
            return (await http.GetFromJsonAsync<Profile>("data/profile.json"))!;
        }
        catch (JsonException ex)
        {
            throw new HttpRequestException("data/profile.json could not be read", ex);
        }
    }
}
