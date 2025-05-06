using System.Collections.ObjectModel;
using System.Windows.Input;
using ITC2Wedstrijd.Data.Repository;
using ITC2Wedstrijd.Models;
using Microsoft.Maui.Controls;

namespace ITC2Wedstrijd.ViewModels;

public class BelgianTeamsViewModel : BaseViewModel
{
    private readonly TeamRepository _teamRepository;
    private bool _isLoading;
    private bool _isRefreshing;
    private Team? _selectedTeam;
    private string _searchQuery = string.Empty;

    public ObservableCollection<Team> Teams { get; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public Team? SelectedTeam
    {
        get => _selectedTeam;
        set => SetProperty(ref _selectedTeam, value);
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public ICommand LoadTeamsCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand TeamSelectedCommand { get; }
    public ICommand FetchTeamsCommand { get; }

    public BelgianTeamsViewModel()
    {
        _teamRepository = new TeamRepository();
        LoadTeamsCommand = new Command(async () => await LoadTeamsAsync());
        RefreshCommand = new Command(async () => await RefreshDataAsync());
        TeamSelectedCommand = new Command<Team>(OnTeamSelected);
        FetchTeamsCommand = new Command(async () => await FetchTeamsAsync());
    }

    private async Task LoadTeamsAsync()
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

    private async Task FetchTeamsAsync()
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

    private async Task RefreshDataAsync()
    {
        IsRefreshing = true;
        await LoadTeamsAsync();
    }

    private void OnTeamSelected(Team team)
    {
        SelectedTeam = team;
        // Handle team selection (e.g., navigate to details page)
    }
}
