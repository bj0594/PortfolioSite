namespace PortfolioSite.Core;

// Who I am: the intro, the menu and the contact section read it from data/profile.json.
public class Profile
{
    public string? Photo { get; set; }
    public bool HasPhoto => throw new NotImplementedException();
}
