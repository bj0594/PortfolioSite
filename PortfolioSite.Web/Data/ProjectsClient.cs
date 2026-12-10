using PortfolioSite.Core;
using System.Net.Http.Json;
using System.Text.Json;

namespace PortfolioSite.Web.Data;

public class ProjectsClient(HttpClient http) : IProjectsClient
{
    // A missing file already gives HttpRequestException. A broken file gives JsonException,
    // so it is turned into HttpRequestException too, and the pages show "Could not load projects".
    public async Task<List<Project>> GetProjectsAsync()
    {
        try
        {
            return await http.GetFromJsonAsync<List<Project>>("data/projects.json") ?? [];
        }
        catch (JsonException ex)
        {
            throw new HttpRequestException("data/projects.json could not be read", ex);
        }
    }

    public Task<List<TerminalLine>> GetTerminalAsync(string path) => throw new NotImplementedException();
}
