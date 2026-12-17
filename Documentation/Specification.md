# Specification – PortfolioSite

## 1 The project in my own words

A portfolio site for employers and recruiters who want to see who I am and what kinds of projects I make.
The front page introduces me with my skills, shows my projects as a list with the one under the mouse in a preview window (a live demo or a screenshot) and a link to the rest on GitHub, lists my experience, and ends with how to contact me. The visitor can open a project to read what I made and learned, go to its live demo or GitHub repo, or open my CV.
Delivered as a Blazor WebAssembly site on GitHub Pages, on my own domain joakimblytt.no, built from a public GitHub repo.

Parts: Core, Web, Workflows, Docs, Mermaid

## 2 Requirements

Main flow: an employer opens the site, reads who I am, moves the mouse over my projects (or taps them on a phone), opens one, and goes on to its live demo or its repo on GitHub. From any page they can open my CV or find out how to contact me.

Frontend: the main flow can be done in the browser (front page with intro, projects and contact; project page)  ✔ (first version) ProjectsPage_TwoInTheFile_ShowsOneItemEach, ProjectDetailsPage_KnownKey_ShowsTheDetails, ProjectDetailsPage_KnownKey_ShowsTheTitle, ProjectDetailsPage_WithOptionalUrl_ShowsBothLinks. ✔ (new design) IntroSection_WithProfile_ShowsNameRoleAndIntro, ProjectsPage_ClickSecondItem_SelectsOnlyItAndOpenGoesToItsPage, ProjectsPage_WideScreenAndDemo_SelectedShowsTheLivePreview, MainLayout_WithProfile_ResumeOpensInANewTab, ContactSection_WithProfile_LinksEmailLinkedInAndGitHub. ✔ (design finished) ProjectDetailsPage_KnownKey_ShowsAboutTechAndWhatILearnedAsSections, ProjectDetailsPage_UnknownKey_StillLinksBackToAllProjects. ✔ (list and window) ProjectsPage_WideScreen_ListShowsEachSummaryAndThePreviewWindowShowsTheSelected, ProjectsPage_MouseOverSecondItem_SelectsIt, ProjectsPage_EnterOnSecondItem_OpensItsPage, ProjectMedia_TerminalRun_ShowsEachLineWithTheCommandsMarked, MainLayout_WithProfile_LogoShowsInitialsAndHandleAndLinksToTheTop, ExperienceSection_WithTwo_ShowsPeriodTitleAndPlaceInOrder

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

The list and the window (MUST, from the design in Mockups/design-3-*.png):

- The projects are a list on the left (number, title, summary, tech and kind), and the selected one is in a window on the right, with its picture, title, "GitHub" and "Open" and its summary
- The mouse over a project selects it when it rests there for a moment (no click needed). Clicking or tapping selects it at once (a phone has no mouse)
- With the keyboard: Tab selects the next project, and Enter opens its page
- Each project can show its kind ("Web app", "API" or "Terminal")
- A terminal app runs live in the window: the same program, built for the browser in its own repo
- Under the list, a link to my GitHub profile: "More projects on GitHub"
- A logo at the top left instead of my name: my initials as a monogram, JB
- A short headline in large text at the top of the intro, before the intro text
- My skills as plain text under the intro
- An Experience section between the projects and the contact section: period, title and place, newest first
- The tab shows my name and role, and the site has its own icon

Rules:

- A project without an image shows a placeholder
- When projects.json cannot be read (missing or broken), the page shows "Could not load projects"
- When the list is empty, the page shows "No projects yet"
- When a project address does not exist, the page shows "Project not found"
- The live preview is only shown for the selected project, and only when it has a demo. Otherwise the project shows its image or the placeholder
- On a wide screen (at least 768 px) the live preview can be used where it is, and a "Live demo" button opens it in a new tab. On a narrow screen it is only shown, as a small picture of the whole app: a tap on it opens the demo in a new tab, like the "Live demo" button next to it
- On a phone, a link in the menu closes the menu
- The intro shows the photo only when the profile has one
- When profile.json cannot be read, the intro and the contact section are left out, and the projects are still shown
- A project is only selected by the mouse when the mouse has rested on it for 0.15 seconds, and not if the mouse leaves it before that
- The link to more projects is left out when profile.json cannot be read
- The Experience section is left out when the profile has no experience

Later / bonus (NOT NOW):

- Scrolling selects the project in the middle of the screen on a phone (instead of tapping)
- "Tap to try" on the live preview, so the mouse wheel scrolls the page and not the demo
- A contact form
- Featured projects first, then the rest by date
- Hide a project without removing it from the file
- Fetch stars and last update from the GitHub API
- Filter by tech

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

The current design: calm and dark with one yellow accent, the projects as a list with the selected one beside it ([desktop](Mockups/design-3-desktop.png), [phone](Mockups/design-3-phone.png), [project page](Mockups/design-3-project-page.png)). The second design, with editor windows, is in Mockups/design-2-*.png.

![The current design, desktop](Mockups/design-3-desktop.png)

## 4 Interface

```text
Project: Slug (string), Title (string), Summary (string), Description (string),
         Learned (string), Tech (List<string>), Kind (string), Image (string?), RepoUrl (string),
         DemoUrl (string?)
Example: "excel-clone", "ExcelClone", "A spreadsheet in the terminal", "...", "Generics in practice",
         ["C#", "Generics"], "Terminal", null, "https://github.com/bj0594/Excel-Clone",
         "https://bj0594.github.io/Excel-Clone/"

Project
- bool HasDemo                → true when DemoUrl is set and not blank
- string ImageOrPlaceholder   → Image, or "images/placeholder.png" when Image is missing or blank

ProjectService(List<Project> projects)
- List<Project> GetProjects()       → all projects, in the order of the file
- Project GetProject(string slug)   → the project with that slug
                                      unknown slug: KeyNotFoundException

Profile: Name (string), Role (string), Headline (string), Intro (string), Photo (string?), Skills (List<string>),
         Experience (List<Experience>), Email (string), LinkedInUrl (string?), GitHubUrl (string), ResumeUrl (string)
Example: "<my name>", "Backend developer, C# / .NET", "I build backend systems ...", "...", "images/me.jpg", ["C#", "Docker"], [...], "<my email>",
         "https://www.linkedin.com/in/<me>", "https://github.com/bj0594", "files/resume.pdf"

Experience: Period (string), Title (string), Place (string)
Example: "2026 – now", "C# and .NET developer programme", "Kodehode, Bergen"

Profile
- bool HasPhoto               → true when Photo is set and not blank
- bool HasLinkedIn            → true when LinkedInUrl is set and not blank
- string Initials             → the first letter of each word in Name, in lower case: "Joakim Blytt" → "jb", "" → ""
```

Dependencies: none in Core. The Web project reads the projects and the profile from the data files, and asks IScreen whether the screen is wide.

### Web pages

```text
Hosting: Blazor WebAssembly on GitHub Pages, on joakimblytt.no (DNS at Domeneshop)
Client:  data files (see Data files)
Menu:    the logo, a monogram of <Initials> (to the top of /), Projects (/#projects), Contact (/#contact),
         Resume (the only button: ResumeUrl in a new tab). The same on every page.
         Narrow screen: the monogram and a ≡ button that shows and hides the links.
Footer:  © <year> <Name>, the test status (the badge of ci.yml) and a link to the source. The same on every page.
Tab:     "<Name> – <Role>" on the front page, "<Title> – <Name>" on a project page, and the icon favicon.svg

ProjectsPage        /                 sections: IntroSection (#about), the projects (#projects), ExperienceSection (#experience),
                                                ContactSection (#contact)
  IntroSection                        shows:  photo when HasPhoto, name, role, the headline when it is set, intro, and the skills as text
  the projects                        shows:  a list with one item per project: number, title, summary, tech, kind
                                      wide:   the selected project in a window beside the list: ProjectMedia,
                                              the title, "GitHub" and "Open", and the summary
                                      narrow: the selected item shows ProjectMedia and the buttons inside the list,
                                              with "Live demo" when HasDemo
                                      does:   the first project is selected at start. The mouse resting on a project for
                                              0.15 s, focus (Tab) or a click selects it. Enter or "Open" opens the project page.
                                              Under the list: "More projects on GitHub" (GitHubUrl, in a new tab)
                                      calls:  GET data/projects.json, GET data/profile.json
                                      states: loading, empty ("No projects yet"), error ("Could not load projects")
  ExperienceSection                   shows:  one line per experience: period, title, place, in the order of the file
                                      states: no experience → left out
  ContactSection                      shows:  "Email" (mailto:<Email>), "LinkedIn" when HasLinkedIn, "GitHub"
  IntroSection, ExperienceSection     calls:  GET data/profile.json
  and ContactSection                  states: profile cannot be read → all three are left out
ProjectMedia        (component)       shows:  the live demo (iframe) when HasDemo: to use on a wide screen, and on a narrow
                                              screen with a link over it that opens the demo in a new tab.
                                              Otherwise the image or the placeholder
ProjectDetailsPage  /projects/{slug}  shows:  "← All projects" (also when not found), title, ProjectMedia in a window,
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
IProjectsClient
- Task<List<Project>> GetProjectsAsync()              → GET data/projects.json; HttpRequestException when missing or broken
```

### Data files

```text
File:   PortfolioSite.Web/wwwroot/data/projects.json   (GET data/projects.json)
Fields: slug (string), title (string), summary (string), description (string), learned (string),
        tech (string[]), kind (string: "Web app", "API" or "Terminal"), image (string, optional),
        repoUrl (string), demoUrl (string, optional)
New project: add an object to the file, commit and push

File:   PortfolioSite.Web/wwwroot/data/profile.json    (GET data/profile.json)
Fields: name, role, intro, photo (optional), skills (string[]), experience (objects with period, title and place,
        newest first), email, linkedInUrl (optional), gitHubUrl, resumeUrl (all strings unless stated)

CV:     PortfolioSite.Web/wwwroot/files/resume.pdf
Photo:  PortfolioSite.Web/wwwroot/images/ (the file name goes in photo)
```

## 5 Test list

### List the projects
- [x] Core: all projects are listed in the order of the file
- [x] Web: the page shows one item per project in the list
- [x] Web client: GetProjectsAsync calls GET data/projects.json and reads the list

### Show a placeholder when a project has no image
- [x] Core: ImageOrPlaceholder gives the placeholder when Image is missing or blank
- [x] Web: the selected project shows the placeholder image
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
- [x] Web: each item in the list shows the title, the summary and the tech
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
- [x] Web: the menu shows the logo, linking to the top of the front page (see The logo)
- [x] Web: "Projects" and "Contact" link to their sections on the front page, also from the project page
- [x] Web: "Resume" is a button that opens ResumeUrl in a new tab
- [x] Web: the ≡ button shows and hides the links

### Select a project
- [x] Web: the first project is selected when the page opens
- [x] Web: clicking an item selects it, and only one project is selected at a time
- [x] Web: only the selected project shows the "GitHub" and "Open" buttons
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

### The selected card shows only its title and buttons (replaced by The list and the window)
- [x] ~~Web: the selected card shows the title and the buttons, its summary is in the about beside it, and the other cards show their summary [client data]~~

### The project page like the mockup
- [x] Web: the project page links back to all projects, also when the project is not found [client data] [link]
- [x] Web: the project page shows "About", "Tech" (one per line) and "What I learned" [client data]
- [x] Web: "Repo on GitHub" and "Live demo" open in a new tab [client data] [link]

### The list and the window
- [x] Web: on a wide screen, the list shows each summary, and the window shows the selected project [client data] [link]
- [x] Web: an item shows the kind of the project [client data]

### Select a project with the mouse or the keyboard
- [x] Web: the mouse over an item selects it [client data]
- [x] Web: focus on an item (Tab) selects it [client data]
- [x] Web: Enter on an item opens its page [link]

### ~~A run in the terminal as the demo~~ (removed: the terminal apps have live demos now)
- [x] ~~Core: Parse makes a line a command only when it starts with "$ " [computed field]~~
- [x] ~~Core: Parse gives one line per line, also with Windows line endings and a last empty line [computed field]~~
- [x] ~~Core: HasTerminal is true when Terminal is set, and false when it is missing or blank [computed field]~~
- [x] ~~Web client: GetTerminalAsync calls GET <path> and reads the lines [client data]~~
- [x] ~~Web: ProjectMedia shows each line of the run, with the commands marked [client data]~~
- [x] ~~Web: ProjectMedia shows the image when the terminal file is missing [client data]~~

### More projects on GitHub
- [x] Web: under the list, a link to the GitHub profile [client data] [link]
- [x] Web: the link is left out when the profile cannot be read [client data]

### The mouse rests before a project is selected
- [x] Web: the mouse just passing over a project does not select it yet [client data]
- [x] Web: the mouse leaving a project before the delay keeps the one that was selected [client data]

### The logo
- [x] Core: Initials are the first letter of each word in the name, in lower case [computed field]
- [x] ~~Core: Handle is the words in the name in lower case, with dots [computed field]~~ (removed with the third design)
- [x] Web: the logo shows only the initials, and links to the top of the front page [client data] [link]

### The headline
- [x] Web: the intro shows the headline [client data]
- [x] Web: the intro leaves the headline out when the profile has none [client data]

### Skills
- [x] Web: the intro shows each skill [client data]

### Experience
- [x] Web: the Experience section shows period, title and place for each, in the order of the file [client data]
- [x] Web: the Experience section is left out when the profile has none [client data]
- [x] Web: the front page shows the Experience section [client data]

### Infrastructure
- [x] Workflows: build and test run on every push and pull request
- [x] Pages: the published page answers 200 on joakimblytt.no, with the base href at the root
- [x] Pages: a page address opens the site too (404.html)
- [x] Pages: each project page answers 200 (a copy of index.html as projects/{slug}.html)

Manual checks:
- [x] The workflow is green in Actions
- [x] Frontend: the main flow works in the browser (first version)
- [ ] The site opens on https://joakimblytt.no, also on a page address, and www.joakimblytt.no and bj0594.github.io/PortfolioSite go to it
- [ ] The site is readable on a phone
- [ ] Wide or narrow: the live preview shows on a wide screen, and the image on a phone (IsWideAsync uses JavaScript, so it has no .NET test)
- [ ] Each demo with a DemoUrl can be shown in the live preview (some sites refuse to be shown inside another page)
- [ ] The menu links scroll to the sections, also from the project page
- [ ] "Resume" opens the CV, and "Email" opens the mail program
- [ ] Each project has a screenshot in images/, so the published site shows no placeholder
- [ ] The project page looks like the mockup, on a wide screen and on a phone
- [ ] Wide screen: the mouse over a project changes the window without the page jumping, and the list does not move
- [ ] Phone: tapping a project shows its picture and buttons inside the list
- [ ] Keyboard: Tab goes through the projects and changes the window, Enter opens the project page
- [ ] ExcelClone and DigimonBattler run live in the window, and the keyboard works in them after a click
- [ ] Moving the mouse on a slant from a project to the window does not change the window on the way
- [ ] Phone: the demo shows in the list and on the project page, and a tap on it opens the demo in a new tab
- [ ] Phone: the demo shows the whole app, as on a computer, and not the app's own phone layout
- [ ] Phone: the ≡ menu closes after a tap on Projects or Contact
- [ ] PC: "Live demo" under the window opens the demo in a new tab
- [ ] PC: the photo stands to the right of the intro, in the middle of its height, and is sharp. Phone: it stands beside the name
- [ ] The tab shows my name and the {jb} icon, and a shared link shows my photo and the description
- [ ] The test badge in the footer is green

Later questions:
- [ ] Should two projects be allowed to have the same slug?

## 6 Questions, assumptions and decisions

- Decision: the projects are in a JSON file in the repo, and I add them by hand (I choose what is shown, and write my own text)
- Decision: Blazor WebAssembly on GitHub Pages (free, no server)
- Decision: my own domain, joakimblytt.no, on GitHub Pages. Still no server: the domain points to GitHub with A, AAAA and CNAME records at Domeneshop, and is verified on my GitHub account so no one else can take it. The base href is "/", since the site is at the root of the domain
- Decision: no API, no database, no Docker and no login (the site only reads files)
- Decision: a project page has a readable address, /projects/{slug}, instead of an id
- Decision: the projects are shown in the order of the file (featured first and sorting by date are in Later)
- Decision: a 404.html redirect on GitHub Pages, so /projects/{slug} also works when opened directly
- Decision: pages.yml also puts a copy of index.html at projects/{slug}.html for each project, which GitHub Pages serves at /projects/{slug}, so a project address answers 200, not 404. A shared link then gets a preview (LinkedIn and the like), and the pages can be found in a search
- Decision: a missing or broken projects.json gives the same message, "Could not load projects": the client turns a broken file into HttpRequestException, so the pages only catch one kind of error
- Decision: no test for the loading state ("Loading…"): it only shows for a moment, and it is not a rule in §2
- Decision: the documentation is in Documentation/: this file, the diagrams (Mermaid files in diagrams/, saved as SVG and shown as images) and the mockups
- Decision: the mockups are Excalidraw files in Mockups/, with a PNG next to them, so they show on GitHub
- Decision (new design): the front page has an intro, the projects with one selected at a time, and a contact section, from the mockups in Mockups/
- Decision: a project is selected by clicking, and the first is selected when the page opens (selecting by scrolling is in Later)
- Decision: the live preview (an iframe with DemoUrl) is only for the selected project, and only on a wide screen (at least 768 px). On a phone it shows the image and a "Live demo" button: an iframe on a phone catches the scrolling, is too small to use, and loads a whole app over mobile data
- Decision: IScreen (IsWideAsync, with JavaScript matchMedia) decides wide or narrow once when a page opens, so the pages can be tested with FakeScreen
- Decision: the menu has my name on the left, "Projects" and "Contact" as links, and "Resume" as the only button (the most important action for a recruiter)
- ~~Decision: no Experience section (the CV covers it)~~ (replaced by the Experience section below)
- Decision: no contact form (it needs a server or an outside service, and gets spam). Email, LinkedIn and GitHub instead
- Decision: the profile (name, role, intro, photo, links, CV) is in data/profile.json, like the projects, so I change my text without changing code. The CV is a PDF in wwwroot/files/
- Decision: ProjectsPage stays the page at /, with IntroSection and ContactSection (in Components/) as components on it. They and the menu each read profile.json themselves, so each can be left out on its own
- Decision: tests from the first version that change with the new design: ProjectsPage_TwoInTheFile_EachCardLinksToItsPage (now "Open" on the selected project), ProjectsPage_OneInTheFile_CardShowsTitleSummaryAndTech (the tech moves to the about beside the selected card) and MainLayout_Always_LinksTheFrontPage (the new menu). They are changed in the cycles for Select a project, Show the title, summary and tech, and The menu
- Decision: tests that changed when the design was finished: ProjectsPage_OneInTheFile_CardShowsTitleAndSummaryAndAboutShowsTech (now ...CardShowsTitleAndAboutShowsSummaryAndTech: the selected card no longer repeats the summary), and ProjectDetailsPage_KnownKey_ShowsTheTitleAndTech (now ...ShowsTheTitle: the tech is a list, checked by ProjectDetailsPage_KnownKey_ShowsAboutTechAndWhatILearnedAsSections)
- ~~Decision: the projects are TailorManager, BookKeeper and this site~~ (replaced: see the projects below)
- ~~Decision: TailorManager and BookKeeper need an API and a database, so they have no demo: their screenshot shows instead~~ (replaced: BookKeeper has a live demo, see below)
- ~~Decision: BookKeeper runs live in the browser. Its frontend is Blazor WebAssembly, and on GitHub Pages it uses the rules from its Core project in the browser instead of the API, with demo accounts. TailorManager needs its API and database, so its screenshot shows instead~~ (replaced: TailorManager has a live demo too)
- Decision: BookKeeper and TailorManager run live in the browser. Their frontends are Blazor WebAssembly, and on GitHub Pages they use the rules from their Core projects in the browser instead of the API, with demo accounts. So every project in the list has a live demo
- Decision: LinkedIn is optional (linkedInUrl can be null), so the contact section has no link that leads nowhere
- ~~Decision: a dark look like a code editor, with monospace for names, labels and tech~~ (replaced by the third design)
- Decision: the menu stays at the top when the page scrolls, and the sections stop below it (scroll-margin-top)
- Decision (second design): the projects are a list with a preview window beside it, and the mouse over a project selects it. A list that stays still is easier to read than cards that grow and shrink under the mouse, and the window has room for the demo. Clicking still selects (a phone has no mouse)
- Decision: with the keyboard, Tab selects (like the mouse) and Enter opens the project page. Otherwise Tab would have to go through every project to reach the buttons in the window, and the window would change on the way
- Decision: tests that changed with the list and the window: ProjectsPage_TwoInTheFile_ShowsOneCardEach (now ...ShowsOneItemEach), ProjectsPage_OneInTheFile_CardShowsTitleAndAboutShowsSummaryAndTech (now ...ItemShowsTitleSummaryAndTech), ProjectsPage_TwoInTheFile_OnlyTheSelectedShowsAboutAndButtons (now ...OnlyTheSelectedShowsButtons), ProjectsPage_ClickSecondCard_SelectsOnlyItAndOpenGoesToItsPage (now ...ClickSecondItem...), and MainLayout_WithProfile_NameLinksToTheTop (now ...LogoShowsInitialsAndHandleAndLinksToTheTop). ProjectsPage_TwoInTheFile_SummaryIsInTheAboutOfTheSelectedAndInTheCardOfTheOther is removed: every item shows its summary now, checked by ProjectsPage_WideScreen_ListShowsEachSummaryAndThePreviewWindowShowsTheSelected
- Decision: the projects are TailorManager, BookKeeper, ExcelClone and DigimonBattler. This site is not in the list, since the visitor is already on it. BoardGameLibrary is out: an API without a frontend cannot be shown live without a server. A link under the list shows that there are more projects on GitHub
- ~~Decision: a terminal app shows a real run copied from the terminal~~ (replaced: the terminal apps run live)
- Decision: ExcelClone and DigimonBattler run live in the browser. Each repo has a Blazor WebAssembly project that builds the same source files as the terminal application, with a terminal in memory instead of Console, and publishes it on its own GitHub Pages. The portfolio shows it with demoUrl, like any other demo
- Decision: the mouse must rest on a project for 0.15 s before it is selected, and leaving the project before that cancels it. Otherwise the window changed when the mouse passed over other projects on its way to a live demo
- Decision: on a phone, the demo is shown but not used where it is: it is too small for the keys and the screen, and a demo that took taps would stop the page from scrolling under a finger. A tap opens it in a new tab, where it has the whole screen. The demo has no label of its own, since the "Live demo" button next to it says the same. Shown inside the portfolio, the demos leave out their keys for a touch screen (in their own repos) Tests changed: ProjectsPage_NarrowScreenAndDemo_SelectedShowsTheImageAndALiveDemoButton (now ...SelectedShowsTheDemoToTapAndALiveDemoButton) and ProjectDetailsPage_NarrowScreenAndDemo_ShowsTheImage (now ...ShowsTheDemoToTap)
- Decision: tests removed with the recorded runs: TerminalLineTests (4), HasTerminal_DependsOnTerminal (4), GetTerminalAsync_FileWithACommandAndOutput_ReturnsTheLines, and ProjectMediaTests (2). ProjectsPage_MouseOverSecondItem_SelectsIt now waits for the selection
- Decision: ProjectMedia (in Components/) decides the picture of a project in one place, for the list, the window and the project page
- Decision: on a phone, the demo is laid out three times as wide as the space for it, and drawn at a third of the size (CSS transform). So it shows the whole app as on a computer, like a screenshot that is always up to date, and not the app's own phone layout squeezed into a small frame
- Decision: the "Live demo" button is also under the window on a wide screen. The window is about 630 px wide, which is enough for the terminal programs, but small for TailorManager and BookKeeper
- Decision: a link in the menu closes the menu (MainLayout.CloseMenu), and the ≡ button says if the menu is open (aria-expanded)
- Decision: the photo stands to the right of the intro on a PC, in the space the text left empty, in the middle of its height. It is never drawn bigger than the file (339 × 372 px), so it is sharp: stretched to the height of the text, it was blurry. A rectangle with rounded corners, like the buttons and the demo window. On a phone it is small beside the name, so the projects are not pushed further down. Only CSS: IntroSection is the same
- Decision: the logo is made from the name in profile.json (Initials in Core), so it follows the name
- Decision (third design): no editor windows, terminal prompts, comment headings, gradients, dot grids or glows. Together they made the site look like many AI-generated portfolios. Instead: a calm dark look with one yellow accent, so the projects are what stands out
- Decision: the intro opens with a short headline from profile.json, and the experience is short and beside the contact section, so the page reads as a portfolio and not as a CV
- Decision: one font, Fira Sans, served from the site itself (wwwroot/fonts, SIL Open Font License). It looks the same on every machine, and no request goes to Google Fonts
- Decision: tests that changed with the third design: MainLayout_WithProfile_LogoShowsInitialsAndHandleAndLinksToTheTop (now ...LogoShowsOnlyTheInitialsAndLinksToTheTop), and Handle_FromName_IsTheWordsInLowerCaseWithDots is removed with Handle
- Decision: the skills and the experience are in profile.json, like the rest of the profile, so I change them without changing code
- Decision: the test status in the footer is the badge from GitHub Actions, so it shows the real result of ci.yml and not a number I have to keep up to date
- Assumption: every project in the file has a public repo on GitHub (the internal database for Stiftelsen Hulen is on the CV, but not on the site)
- Assumption: the demos can be shown in an iframe (GitHub Pages allows it). A demo that refuses shows an empty frame: then I leave the live preview out for it (checked by hand)
