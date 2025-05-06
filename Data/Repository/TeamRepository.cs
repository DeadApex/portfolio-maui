using System.Net.Http.Json;
using ITC2Wedstrijd.Data.IRepository;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Data.Repository;

public class TeamRepository : BaseRepository, ITeamRepository
{
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://www.thesportsdb.com/api/v1/json/3/search_all_teams.php?s=Soccer&c=Belgium";
    private const string SearchApiUrl = "https://www.thesportsdb.com/api/v1/json/3/searchteams.php?t=";

    public TeamRepository()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<Team>?> GetBelgianTeamsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<TeamsApiResponse>(ApiUrl);
            return response?.Teams;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching teams: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Team>?> SearchTeamsByNameAsync(string teamName)
    {
        if (string.IsNullOrWhiteSpace(teamName))
            return await GetBelgianTeamsAsync(); // Return all teams if search is empty

        try
        {
            var url = $"{SearchApiUrl}{Uri.EscapeDataString(teamName)}";
            var response = await _httpClient.GetFromJsonAsync<TeamsApiResponse>(url);
            return response?.Teams;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error searching teams: {ex.Message}");
            return null;
        }
    }

}
