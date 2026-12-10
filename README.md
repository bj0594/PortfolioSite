# PortfolioSite

Live: https://joakimblytt.no/

A portfolio site for employers and recruiters who want to see who I am and what kinds of projects I make.
The visitor moves the mouse over the projects to see each one in a preview window (a live demo, a run in the terminal, or a screenshot), opens a project to read what I made and learned, and goes on to its GitHub repo.

How the site works, page by page: [Specification.md](Documentation/Specification.md#3-flow) (the main flow and the site map).

## Frontend

The site is a Blazor WebAssembly app in `PortfolioSite.Web`. It has no server: it reads the projects from `wwwroot/data/projects.json`, the profile from `wwwroot/data/profile.json`, and the terminal runs from `wwwroot/data/terminal/`.

- Live: https://joakimblytt.no/ (GitHub Pages with my own domain, published by `.github/workflows/pages.yml` on every push to main)
- Locally: `dotnet run --project PortfolioSite.Web`, and open the address in the log.

## Add a project

1. Add an object to `PortfolioSite.Web/wwwroot/data/projects.json`, where it should stand in the list. The fields are in [Specification.md](Documentation/Specification.md#data-files).
2. Put a screenshot in `PortfolioSite.Web/wwwroot/images/` (16:9, like 1280 × 720), and its path in `image`, like `"images/tailor-manager.png"`. Without an image, the site shows a placeholder.
3. A terminal app: run it, copy the run from the terminal into `PortfolioSite.Web/wwwroot/data/terminal/<slug>.txt`, and put that path in `terminal`. Start each command you typed with `$ `, like `$ dotnet run`. Every other line is shown as the program wrote it.
4. Set `kind` to `Web app`, `API` or `Terminal`.
5. Commit and push. The site is published again when the Pages workflow is green.

## Change the profile

The intro, the logo, the experience and the contact section read `PortfolioSite.Web/wwwroot/data/profile.json`: name, role, headline, intro text, photo, skills, experience, email, LinkedIn, GitHub and the CV.

1. Change the text in `profile.json`.
2. Put the photo in `PortfolioSite.Web/wwwroot/images/`, and its path in `photo` (optional: without a photo, the intro has none).
3. Put the CV in `PortfolioSite.Web/wwwroot/files/resume.pdf`.
4. Without a LinkedIn profile, set `linkedInUrl` to `null`: the contact section then shows "Email" and "GitHub".

## Run the tests

From the repo root:

```powershell
dotnet test
```

88 tests:

- 30 for the rules in Core (`PortfolioSite.Tests`)
- 58 for the pages, the sections, the menu and the clients (`PortfolioSite.Web.Tests`)

The Pages workflow also checks the published site: the front page and a page address on joakimblytt.no answer with the base href at the root.

## Project structure

| Project | What it is |
| --- | --- |
| `PortfolioSite.Core` | The types and the rules (`Project`, `ProjectService`, `Profile`, `Experience`, `TerminalLine`) |
| `PortfolioSite.Tests` | Tests for Core |
| `PortfolioSite.Web` | Frontend: Blazor pages (`Pages/`), the intro, experience and contact sections and the picture of a project (`Components/`), the menu (`Layout/`), and the clients and the screen width (`Data/`) |
| `PortfolioSite.Web.Tests` | Frontend tests: the pages, sections and menu with bUnit and fakes, the clients with a stubbed HttpClient |
