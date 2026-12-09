# PortfolioSite

Live: https://bj0594.github.io/PortfolioSite/

A portfolio site for employers and recruiters who want to see what kinds of projects I make.
The visitor can browse the projects I have chosen, open a project to read what I made and learned, and go to its live demo or GitHub repo.

How the site works, page by page: [Specification.md](Documentation/Specification.md#3-flow) (the main flow and the site map).

## Frontend

The site is a Blazor WebAssembly app in `PortfolioSite.Web`. It has no server: it reads the projects from `wwwroot/data/projects.json`.

- Live: https://bj0594.github.io/PortfolioSite/ (published by `.github/workflows/pages.yml` on every push to main)
- Locally: `dotnet run --project PortfolioSite.Web`, and open the address in the log.

## Add a project

1. Add an object to `PortfolioSite.Web/wwwroot/data/projects.json`, where it should stand in the list. The fields are in [Specification.md](Documentation/Specification.md#data-files).
2. Put a screenshot in `PortfolioSite.Web/wwwroot/images/` (16:9, like 1280 × 720), and its path in `image`, like `"images/tailor-manager.png"`. Without an image, the site shows a placeholder.
3. Commit and push. The site is published again when the Pages workflow is green.

## Change the profile

The intro, the menu and the contact section read `PortfolioSite.Web/wwwroot/data/profile.json`: name, role, intro text, photo, email, LinkedIn, GitHub and the CV.

1. Change the text in `profile.json`.
2. Put the photo in `PortfolioSite.Web/wwwroot/images/`, and its path in `photo` (optional: without a photo, the intro has none).
3. Put the CV in `PortfolioSite.Web/wwwroot/files/resume.pdf`.
4. Without a LinkedIn profile, set `linkedInUrl` to `null`: the contact section then shows "Email" and "GitHub".

## Run the tests

From the repo root:

```powershell
dotnet test
```

63 tests:

- 18 for the rules in Core (`PortfolioSite.Tests`)
- 45 for the pages, the sections, the menu and the clients (`PortfolioSite.Web.Tests`)

The Pages workflow also checks the published site: the front page and a page address answer with the right base href.

## Project structure

| Project | What it is |
| --- | --- |
| `PortfolioSite.Core` | The types and the rules (`Project`, `ProjectService`, `Profile`) |
| `PortfolioSite.Tests` | Tests for Core |
| `PortfolioSite.Web` | Frontend: Blazor pages (`Pages/`), the intro and contact sections (`Components/`), the menu (`Layout/`), and the clients and the screen width (`Data/`) |
| `PortfolioSite.Web.Tests` | Frontend tests: the pages, sections and menu with bUnit and fakes, the clients with a stubbed HttpClient |
