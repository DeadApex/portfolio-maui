using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Data.Repository;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class BelgianTeamsViewModel : BaseViewModel
    {
        private readonly TeamRepository _teamRepository;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isRefreshing;

        [ObservableProperty]
        private Team? selectedTeam;

        [ObservableProperty]
        private string searchQuery = string.Empty;

        [ObservableProperty]
        private ObservableCollection<Team> teams = new();

        public BelgianTeamsViewModel()
        {
            _teamRepository = new TeamRepository();
            Title = "Belgian Teams";
        }

        [RelayCommand]
        private async Task LoadTeams()
        {
            if (IsLoading)
                return;

            IsLoading = true;

            try
            {
                var teams = await _teamRepository.GetBelgianTeamsAsync();
                UpdateTeamsList(teams);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading teams: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
                IsRefreshing = false;
            }
        }

        [RelayCommand]
        private async Task RefreshData()
        {
            IsRefreshing = true;
            await LoadTeams();
        }

        [RelayCommand]
        private async Task FetchTeams()
        {
            if (IsLoading)
                return;

            IsLoading = true;

            string currentQuery = SearchQuery;

            try
            {
                List<Team>? teams;

                if (string.IsNullOrWhiteSpace(currentQuery))
                {
                    teams = await _teamRepository.GetBelgianTeamsAsync();
                }
                else
                {
                    teams = await _teamRepository.SearchTeamsByNameAsync(currentQuery);
                }

                UpdateTeamsList(teams);
                SearchQuery = string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching teams: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void TeamSelected(Team team)
        {
            SelectedTeam = team;
            // Handle team selection (e.g., navigate to details page)
        }

        private void UpdateTeamsList(List<Team>? teams)
        {
            Teams.Clear();
            if (teams != null)
            {
                foreach (var team in teams)
                {
                    Teams.Add(team);
                }
            }
        }
    }
}


