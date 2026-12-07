# PortfolioSite

Live: https://bj0594.github.io/PortfolioSite/

A portfolio site for employers and recruiters who want to see what kinds of projects I make.
The visitor can browse the projects I have chosen, open a project to read what I made and learned, and go to its live demo or GitHub repo.

How the site works, page by page: [Specification.md](Specification.md#3-flow) (the main flow and the site map).

## Frontend

The site is a Blazor WebAssembly app in `PortfolioSite.Web`. It has no server: it reads the projects from `wwwroot/data/projects.json`.

- Live: https://bj0594.github.io/PortfolioSite/ (published by `.github/workflows/pages.yml` on every push to main)
- Locally: `dotnet run --project PortfolioSite.Web`, and open the address in the log.

## Add a project

1. Add an object to `PortfolioSite.Web/wwwroot/data/projects.json`, where it should stand in the list. The fields are in [Specification.md](Specification.md#data-file).
2. Put the image in `PortfolioSite.Web/wwwroot/images/` (optional: without an image, the site shows a placeholder).
3. Commit and push. The site is published again when the Pages workflow is green.

## Run the tests

From the repo root:

```powershell
dotnet test
```

28 tests:

- 10 for the rules in Core (`PortfolioSite.Tests`)
- 18 for the pages, the menu and the client (`PortfolioSite.Web.Tests`)

The Pages workflow also checks the published site: the front page and a page address answer with the right base href.

## Project structure

| Project | What it is |
| --- | --- |
| `PortfolioSite.Core` | The project type and the rules (`Project`, `ProjectService`) |
| `PortfolioSite.Tests` | Tests for Core |
| `PortfolioSite.Web` | Frontend: Blazor pages (`Pages/`), the menu (`Layout/`) and the client that reads the data file (`Data/`) |
| `PortfolioSite.Web.Tests` | Frontend tests: the pages with bUnit and a fake client, the client with a stubbed HttpClient |
