using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PortfolioSite.Web;
using PortfolioSite.Web.Data;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IProjectsClient, ProjectsClient>();
builder.Services.AddScoped<IProfileClient, ProfileClient>();
builder.Services.AddScoped<IScreen, BrowserScreen>();

await builder.Build().RunAsync();
