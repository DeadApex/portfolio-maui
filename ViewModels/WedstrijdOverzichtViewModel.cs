using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdOverzichtViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;

        [ObservableProperty]
        public ObservableCollection<Ploeg> ploeg;

        [ObservableProperty]
        public Wedstrijd selectedWedstrijd;

        [ObservableProperty]
        private ObservableCollection<PloegStatistic> ploegStatistics;

        private WedstrijdRepository _wedstrijdRepository;

        public WedstrijdOverzichtViewModel(WedstrijdRepository wedstrijdRepository)
        {
            _wedstrijdRepository = wedstrijdRepository;

            Title = "Wedstrijden Overzicht";
            RefreshWedstrijden();
            UpdatePloegStatistics();
        }

        private void RefreshWedstrijden()
        {
            Wedstrijden = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.OphalenWedstrijdenMetPloegen());

            SelectedWedstrijd = new Wedstrijd();
            SelectedWedstrijd.Datum = DateTime.Now;
            Title = "Wedstrijden Overzicht";
        }



        private void UpdatePloegStatistics()
        {
            var teamStats = new ObservableCollection<PloegStatistic>();
            var resultsDictionary = GetTeamMatchResults();
            foreach (var team in resultsDictionary)
            {
                var stat = new PloegStatistic
                {
                    Naam = team.Key,
                    Wins = team.Value.Wins,
                    Losses = team.Value.Losses,
                    Draws = team.Value.Draws
                };
                teamStats.Add(stat);
            }
            PloegStatistics = teamStats;
        }

        private Dictionary<string, (int Wins, int Losses, int Draws)> GetTeamMatchResults()
        {
            // Create an empty dictionary for results
            var results = new Dictionary<string, (int Wins, int Losses, int Draws)>();

            // Safety check
            if (Wedstrijden == null)
                return results;

            // Add all teams to the dictionary first
            foreach (var match in Wedstrijden)
            {
                if (match.Ploeg1 != null && !results.ContainsKey(match.Ploeg1.Naam))
                    results.Add(match.Ploeg1.Naam, (0, 0, 0));

                if (match.Ploeg2 != null && !results.ContainsKey(match.Ploeg2.Naam))
                    results.Add(match.Ploeg2.Naam, (0, 0, 0));
            }

            // Count wins, losses and draws
            foreach (var match in Wedstrijden)
            {
                // Skip if either team is missing
                if (match.Ploeg1 == null || match.Ploeg2 == null)
                    continue;

                string team1Name = match.Ploeg1.Naam;
                string team2Name = match.Ploeg2.Naam;

                // Get current stats
                var team1Stats = results[team1Name];
                var team2Stats = results[team2Name];

                // Update stats based on match result
                if (match.UitslagPloeg1 > match.UitslagPloeg2)
                {
                    // Team 1 wins
                    results[team1Name] = (team1Stats.Wins + 1, team1Stats.Losses, team1Stats.Draws);
                    results[team2Name] = (team2Stats.Wins, team2Stats.Losses + 1, team2Stats.Draws);
                }
                else if (match.UitslagPloeg1 < match.UitslagPloeg2)
                {
                    // Team 2 wins
                    results[team1Name] = (team1Stats.Wins, team1Stats.Losses + 1, team1Stats.Draws);
                    results[team2Name] = (team2Stats.Wins + 1, team2Stats.Losses, team2Stats.Draws);
                }
                else
                {
                    // It's a draw
                    results[team1Name] = (team1Stats.Wins, team1Stats.Losses, team1Stats.Draws + 1);
                    results[team2Name] = (team2Stats.Wins, team2Stats.Losses, team2Stats.Draws + 1);
                }
            }

            return results;
        }



    }
}
