namespace ITC2Wedstrijd.Models;

public class Team
{
    public string? IdTeam { get; set; }
    public string? StrTeam { get; set; }
    public string? StrTeamAlternate { get; set; }
    public string? StrTeamShort { get; set; }
    public string? IntFormedYear { get; set; }
    public string? StrSport { get; set; }
    public string? StrLeague { get; set; }
    public string? StrCountry { get; set; }
    public string? StrStadium { get; set; }
    public string? IntStadiumCapacity { get; set; }
    public string? StrWebsite { get; set; }
    public string? StrFacebook { get; set; }
    public string? StrTwitter { get; set; }
    public string? StrInstagram { get; set; }
    public string? StrDescriptionEN { get; set; }
    public string? StrBadge { get; set; }
    public string? StrLogo { get; set; }
}

public class TeamsApiResponse
{
    public List<Team>? Teams { get; set; }
}
