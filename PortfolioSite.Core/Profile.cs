namespace PortfolioSite.Core;

// Who I am: the intro, the menu and the contact section read it from data/profile.json.
public class Profile
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string Intro { get; set; } = "";
    public string Headline { get; set; } = "";
    public string? Photo { get; set; }
    public List<string> Skills { get; set; } = [];
    public List<Experience> Experience { get; set; } = [];
    public string Email { get; set; } = "";
    public string? LinkedInUrl { get; set; }
    public string GitHubUrl { get; set; } = "";
    public string ResumeUrl { get; set; } = "";
    public bool HasPhoto => !string.IsNullOrWhiteSpace(Photo);
    public bool HasLinkedIn => !string.IsNullOrWhiteSpace(LinkedInUrl);
    public string Initials =>
        string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(word => char.ToLowerInvariant(word[0])));
    public string Handle =>
        string.Join('.', Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
}
