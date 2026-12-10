using PortfolioSite.Core;

namespace PortfolioSite.Web.Data;

public interface IProjectsClient
{
    Task<List<Project>> GetProjectsAsync();
    Task<List<TerminalLine>> GetTerminalAsync(string path);
}
