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

    // A missing file gives HttpRequestException, and the picture of the project is shown instead.
    public async Task<List<TerminalLine>> GetTerminalAsync(string path) =>
        TerminalLine.Parse(await http.GetStringAsync(path));
}
