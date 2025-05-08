namespace ITC2Wedstrijd.Data.IRepository
{
    public interface ITeamRepository
    {
        Task<List<Team>?> GetBelgianTeamsAsync();
        Task<List<Team>?> SearchTeamsByNameAsync(string teamName);
    }
}