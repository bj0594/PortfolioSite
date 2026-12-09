# Specification – PortfolioSite

## 1 The project in my own words

A portfolio site for employers and recruiters who want to see who I am and what kinds of projects I make.
The front page introduces me, shows my projects with one selected at a time (live on a wide screen), and ends with how to contact me. The visitor can open a project to read what I made and learned, go to its live demo or GitHub repo, or open my CV.
Delivered as a Blazor WebAssembly site on GitHub Pages, built from a public GitHub repo.

Parts: Core, Web, Workflows, Docs, Mermaid

## 2 Requirements

Main flow: an employer opens the site, reads who I am, clicks through my projects, opens one, and goes on to its live demo or its repo on GitHub. From any page they can open my CV or find out how to contact me.

Frontend: the main flow can be done in the browser (front page with intro, projects and contact; project page)  ✔ (first version) ProjectsPage_TwoInTheFile_ShowsOneCardEach, ProjectDetailsPage_KnownKey_ShowsTheDetails, ProjectDetailsPage_KnownKey_ShowsTheTitle, ProjectDetailsPage_WithOptionalUrl_ShowsBothLinks. ✔ (new design) IntroSection_WithProfile_ShowsNameRoleAndIntro, ProjectsPage_ClickSecondCard_SelectsOnlyItAndOpenGoesToItsPage, ProjectsPage_WideScreenAndDemo_SelectedShowsTheLivePreview, MainLayout_WithProfile_ResumeOpensInANewTab, ContactSection_WithProfile_LinksEmailLinkedInAndGitHub. ✔ (design finished) ProjectDetailsPage_KnownKey_ShowsAboutTechAndWhatILearnedAsSections, ProjectDetailsPage_UnknownKey_StillLinksBackToAllProjects

Core (MUST):

- List the projects from projects.json in the order of the file (with title, short description, tech and image)
- Open a project page (with the full description, what I learned, tech and links)
- Link each project to its repo on GitHub
- Show a "Live demo" button when the project has a demo address

New design (MUST, from the mockups in Mockups/):

- Show an intro at the top: my name, my role, a few sentences and a photo (from profile.json)
- A menu on every page: my name on the left (to the top of the front page), "Projects" and "Contact" as links, and "Resume" as the only button
- One project is selected at a time: the first when the page opens, and the one the visitor clicks after that
- The selected project is big, and shows its short about (title, summary, tech) beside it, a "GitHub" and an "Open" button, and a live preview of its demo on a wide screen
- The projects that are not selected are smaller and grey, and show their image
- "Open" goes to the project page
- "Resume" opens my CV (a PDF) in a new tab
- A contact section at the bottom, with "Email" (a mail link), "LinkedIn" and "GitHub"

Finishing the design (MUST, from the mockups in Mockups/):

- The selected card shows only its title and the buttons: the summary is in the about beside it
- The project page has "← All projects" at the top, the preview with "Repo on GitHub" and "Live demo" under it, and "About", "Tech" and "What I learned" as boxes
- "Repo on GitHub" and "Live demo" open in a new tab, like the buttons on the front page
- LinkedIn is optional: without it, the contact section shows "Email" and "GitHub"

Rules:

- A project without an image shows a placeholder
- When projects.json cannot be read (missing or broken), the page shows "Could not load projects"
- When the list is empty, the page shows "No projects yet"
- When a project address does not exist, the page shows "Project not found"
- The live preview is only shown on a wide screen (at least 768 px), only for the selected project, and only when it has a demo. Otherwise the project shows its image or the placeholder
- On a narrow screen, the selected project shows a "Live demo" button instead of the live preview, when it has a demo
- The intro shows the photo only when the profile has one
- When profile.json cannot be read, the intro and the contact section are left out, and the projects are still shown

Later / bonus (NOT NOW):

- Scrolling selects the project in the middle of the screen (instead of clicking)
- "Tap to try" on the live preview, so the mouse wheel scrolls the page and not the demo
- An Experience section
- A contact form
- Featured projects first, then the rest by date
- Hide a project without removing it from the file
- Fetch stars and last update from the GitHub API
- Filter by tech
- Live terminal for console applications

## 3 Flow

![Main flow](diagrams/main-flow.svg)

An employer opens the site, reads the intro, clicks through the projects, and opens one, the CV or the contact links.
Each diamond is a rule from §2. ([Mermaid source](diagrams/main-flow.mmd))

### Pages and navigation

![Site map](diagrams/site-map.svg)

One box per page, and one arrow per link or button. Dotted arrows are the empty and error states. ([Mermaid source](diagrams/site-map.mmd))

### Design

![Mockups](Mockups/mockups.png)

The mockups for the front page (desktop and phone) and the project page. The red notes explain the choices. ([Excalidraw file](Mockups/mockups.excalidraw), [first sketch](Mockups/first-sketch.excalidraw.png))

## 4 Interface

```text
Project: Slug (string), Title (string), Summary (string), Description (string),
         Learned (string), Tech (List<string>), Image (string?), RepoUrl (string), DemoUrl (string?)
Example: "book-keeper", "BookKeeper", "A library API with loans", "...", "TDD with xUnit",
         ["C#", "ASP.NET Core"], "images/book-keeper.png", "https://github.com/bj0594/BookKeeper", null

Project
- bool HasDemo                → true when DemoUrl is set and not blank
- string ImageOrPlaceholder   → Image, or "images/placeholder.png" when Image is missing or blank

ProjectService(List<Project> projects)
- List<Project> GetProjects()       → all projects, in the order of the file
- Project GetProject(string slug)   → the project with that slug
                                      unknown slug: KeyNotFoundException

Profile: Name (string), Role (string), Intro (string), Photo (string?), Email (string),
         LinkedInUrl (string?), GitHubUrl (string), ResumeUrl (string)
Example: "<my name>", "Backend developer, C# / .NET", "...", "images/me.jpg", "<my email>",
         "https://www.linkedin.com/in/<me>", "https://github.com/bj0594", "files/resume.pdf"

Profile
- bool HasPhoto               → true when Photo is set and not blank
- bool HasLinkedIn            → true when LinkedInUrl is set and not blank
```

Dependencies: none in Core. The Web project reads the projects and the profile from the data files, and asks IScreen whether the screen is wide.

### Web pages

```text
Hosting: Blazor WebAssembly on GitHub Pages
Client:  data files (see Data files)
Menu:    <Name> (to the top of /), Projects (/#projects), Contact (/#contact),
         Resume (the only button: ResumeUrl in a new tab). The same on every page.
         Narrow screen: <Name> and a ≡ button that shows and hides the links.

ProjectsPage        /                 sections: IntroSection (#about), the projects (#projects), ContactSection (#contact)
  IntroSection                        shows:  name, role, intro, photo when HasPhoto
  the projects                        shows:  one card per project. The selected one is big, the others small and grey
                                      selected: about beside the card (title, summary, tech; under the card on a narrow screen),
                                                live preview of DemoUrl (iframe) on a wide screen when HasDemo,
                                                otherwise image or placeholder, the title, "GitHub" and "Open" buttons,
                                                "Live demo" button on a narrow screen when HasDemo
                                      not selected: image or placeholder, title, summary
                                      does:   the first project is selected at start, clicking a card selects it,
                                              "Open" opens the project page
                                      calls:  GET data/projects.json
                                      states: loading, empty ("No projects yet"), error ("Could not load projects")
  ContactSection                      shows:  "Email" (mailto:<Email>), "LinkedIn" when HasLinkedIn, "GitHub"
  IntroSection and ContactSection     calls:  GET data/profile.json
                                      states: profile cannot be read → both are left out
ProjectDetailsPage  /projects/{slug}  shows:  "← All projects" (also when not found), title,
                                              live preview on a wide screen when HasDemo, otherwise image or placeholder,
                                              then the boxes "About" (description), "Tech" (one per line) and "What I learned"
                                      does:   "Repo on GitHub" and "Live demo" (when HasDemo) under the preview, in a new tab
                                      calls:  GET data/projects.json
                                      states: loading, not found ("Project not found"), error ("Could not load projects")

IScreen
- Task<bool> IsWideAsync()   → true when the window is at least 768 px wide (JavaScript: matchMedia),
                               asked once when a page opens. PortfolioSite.Web/Data/IScreen.cs, with BrowserScreen
                               (the real one) next to it. The tests use FakeScreen.
IProfileClient
- Task<Profile> GetProfileAsync()   → GET data/profile.json; HttpRequestException when missing or broken
```

### Data files

```text
File:   PortfolioSite.Web/wwwroot/data/projects.json   (GET data/projects.json)
Fields: slug (string), title (string), summary (string), description (string), learned (string),
        tech (string[]), image (string, optional), repoUrl (string), demoUrl (string, optional)
New project: add an object to the file, commit and push

File:   PortfolioSite.Web/wwwroot/data/profile.json    (GET data/profile.json)
Fields: name, role, intro, photo (optional), email, linkedInUrl (optional), gitHubUrl, resumeUrl (all strings)

CV:     PortfolioSite.Web/wwwroot/files/resume.pdf
Photo:  PortfolioSite.Web/wwwroot/images/ (the file name goes in photo)
```

## 5 Test list

### List the projects
- [x] Core: all projects are listed in the order of the file
- [x] Web: the page shows one card per project
- [x] Web client: GetProjectsAsync calls GET data/projects.json and reads the list

### Show a placeholder when a project has no image
- [x] Core: ImageOrPlaceholder gives the placeholder when Image is missing or blank
- [x] Web: the card shows the placeholder image
- [x] Web: the project page shows the placeholder image

### Open a project page
- [x] Core: a project can be found by its slug
- [x] Web: the project page shows the description and what I learned

### Open a project that does not exist
- [x] Core: GetProject fails for an unknown slug
- [x] Web: the page shows "Project not found"

### Link to the repo and the demo
- [x] Core: HasDemo is true when DemoUrl is set, and false when it is missing or blank
- [x] Web: the project page links to the repo, and shows "Live demo" only when HasDemo
- [x] Web: the links say "Repo on GitHub" and "Live demo"

### Empty list and errors
- [x] Web: the projects page shows "Could not load projects" when the file cannot be read
- [x] Web: the page shows "No projects yet" when the list is empty
- [x] Web: the project page shows "Could not load projects" when the file cannot be read

### Show the title, summary and tech
- [x] Web: each card shows the title and the summary, and the selected project shows its tech in the about beside it
- [x] Web: the project page shows the title and the tech

### A missing or broken data file
- [x] Web client: GetProjectsAsync fails with HttpRequestException when the file is missing
- [x] Web client: GetProjectsAsync fails with HttpRequestException when the file is broken (the pages then show "Could not load projects")

### Show who I am
- [x] Core: HasPhoto is true when Photo is set, and false when it is missing or blank
- [x] Web client: GetProfileAsync calls GET data/profile.json and reads the profile
- [x] Web client: GetProfileAsync fails with HttpRequestException when the file is missing or broken
- [x] Web: the intro shows the name, the role and the intro text
- [x] Web: the intro shows the photo only when HasPhoto
- [x] Web: the front page shows the intro above the projects

### The menu
- [x] Web: the menu shows my name, linking to the top of the front page
- [x] Web: "Projects" and "Contact" link to their sections on the front page, also from the project page
- [x] Web: "Resume" is a button that opens ResumeUrl in a new tab
- [x] Web: the ≡ button shows and hides the links

### Select a project
- [x] Web: the first project is selected when the page opens
- [x] Web: clicking a card selects it, and only one project is selected at a time
- [x] Web: only the selected project shows the about beside it, and the "GitHub" and "Open" buttons
- [x] Web: "Open" goes to the project page

### Live preview
- [x] Web: on a wide screen, the selected project with a demo shows its demo in a live preview
- [x] Web: a project without a demo shows its image, also on a wide screen
- [x] Web: projects that are not selected show their image, not a live preview
- [x] Web: on a narrow screen, the selected project shows its image and a "Live demo" button when it has a demo
- [x] Web: the project page shows the live preview on a wide screen, and the image on a narrow screen

### Contact
- [x] Web: the contact section has "Email" (mailto), "LinkedIn" and "GitHub" from the profile
- [x] Web: the intro and the contact section are left out when profile.json cannot be read, and the projects are still shown
- [x] Web: the front page shows the contact section at the bottom
- [x] Web: the menu still shows "Projects" and "Contact" when profile.json cannot be read

### LinkedIn is optional
- [x] Core: HasLinkedIn is true when LinkedInUrl is set, and false when it is missing or blank [computed field]
- [x] Web: the contact section leaves out "LinkedIn" when the profile has none

### The selected card shows only its title and buttons
- [x] Web: the selected card shows the title and the buttons, its summary is in the about beside it, and the other cards show their summary [client data]

### The project page like the mockup
- [x] Web: the project page links back to all projects, also when the project is not found [client data] [link]
- [x] Web: the project page shows "About", "Tech" (one per line) and "What I learned" [client data]
- [x] Web: "Repo on GitHub" and "Live demo" open in a new tab [client data] [link]

### Infrastructure
- [x] Workflows: build and test run on every push and pull request
- [x] Pages: the published page answers 200 with the right base href
- [x] Pages: a page address opens the site too (404.html)

Manual checks:
- [x] The workflow is green in Actions
- [x] Frontend: the main flow works in the browser (first version)
- [ ] The site opens on GitHub Pages, also on a page address
- [ ] The site is readable on a phone
- [ ] Wide or narrow: the live preview shows on a wide screen, and the image on a phone (IsWideAsync uses JavaScript, so it has no .NET test)
- [ ] Each demo with a DemoUrl can be shown in the live preview (some sites refuse to be shown inside another page)
- [ ] The menu links scroll to the sections, also from the project page
- [ ] "Resume" opens the CV, and "Email" opens the mail program
- [ ] Each project has a screenshot in images/, so the published site shows no placeholder
- [ ] The project page looks like the mockup, on a wide screen and on a phone

Later questions:
- [ ] Should two projects be allowed to have the same slug?

## 6 Questions, assumptions and decisions

- Decision: the projects are in a JSON file in the repo, and I add them by hand (I choose what is shown, and write my own text)
- Decision: Blazor WebAssembly on GitHub Pages (free, no server)
- Decision: no API, no database, no Docker and no login (the site only reads files)
- Decision: a project page has a readable address, /projects/{slug}, instead of an id
- Decision: the projects are shown in the order of the file (featured first and sorting by date are in Later)
- Decision: a 404.html redirect on GitHub Pages, so /projects/{slug} also works when opened directly
- Decision: a missing or broken projects.json gives the same message, "Could not load projects": the client turns a broken file into HttpRequestException, so the pages only catch one kind of error
- Decision: no test for the loading state ("Loading…"): it only shows for a moment, and it is not a rule in §2
- Decision: the documentation is in Documentation/: this file, the diagrams (Mermaid files in diagrams/, saved as SVG and shown as images) and the mockups
- Decision: the mockups are Excalidraw files in Mockups/, with a PNG next to them, so they show on GitHub
- Decision (new design): the front page has an intro, the projects with one selected at a time, and a contact section, from the mockups in Mockups/
- Decision: a project is selected by clicking, and the first is selected when the page opens (selecting by scrolling is in Later)
- Decision: the live preview (an iframe with DemoUrl) is only for the selected project, and only on a wide screen (at least 768 px). On a phone it shows the image and a "Live demo" button: an iframe on a phone catches the scrolling, is too small to use, and loads a whole app over mobile data
- Decision: IScreen (IsWideAsync, with JavaScript matchMedia) decides wide or narrow once when a page opens, so the pages can be tested with FakeScreen
- Decision: the menu has my name on the left, "Projects" and "Contact" as links, and "Resume" as the only button (the most important action for a recruiter)
- Decision: no Experience section (the CV covers it), and no contact form (it needs a server or an outside service, and gets spam). Email, LinkedIn and GitHub instead
- Decision: the profile (name, role, intro, photo, links, CV) is in data/profile.json, like the projects, so I change my text without changing code. The CV is a PDF in wwwroot/files/
- Decision: ProjectsPage stays the page at /, with IntroSection and ContactSection (in Components/) as components on it. They and the menu each read profile.json themselves, so each can be left out on its own
- Decision: tests from the first version that change with the new design: ProjectsPage_TwoInTheFile_EachCardLinksToItsPage (now "Open" on the selected project), ProjectsPage_OneInTheFile_CardShowsTitleSummaryAndTech (the tech moves to the about beside the selected card) and MainLayout_Always_LinksTheFrontPage (the new menu). They are changed in the cycles for Select a project, Show the title, summary and tech, and The menu
- Decision: tests that changed when the design was finished: ProjectsPage_OneInTheFile_CardShowsTitleAndSummaryAndAboutShowsTech (now ...CardShowsTitleAndAboutShowsSummaryAndTech: the selected card no longer repeats the summary), and ProjectDetailsPage_KnownKey_ShowsTheTitleAndTech (now ...ShowsTheTitle: the tech is a list, checked by ProjectDetailsPage_KnownKey_ShowsAboutTechAndWhatILearnedAsSections)
- Decision: the projects are TailorManager, BookKeeper and this site, with TailorManager first, so it is selected when the page opens
- Decision: this site has no demoUrl in projects.json, so it is not shown inside itself. TailorManager and BookKeeper need an API and a database, so they have no demo either: their screenshot shows instead
- Decision: LinkedIn is optional (linkedInUrl can be null), so the contact section has no link that leads nowhere
- Decision: a dark look like a code editor, with monospace for names, labels and tech, so the site looks like it is made by a backend developer
- Decision: the menu stays at the top when the page scrolls, and the sections stop below it (scroll-margin-top)
- Assumption: every project in the file has a public repo on GitHub (the internal database for Stiftelsen Hulen is on the CV, but not on the site)
- Assumption: the demos can be shown in an iframe (GitHub Pages allows it). A demo that refuses shows an empty frame: then I leave the live preview out for it (checked by hand)
