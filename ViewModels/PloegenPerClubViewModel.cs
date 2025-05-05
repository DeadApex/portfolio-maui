
namespace ITC2Wedstrijd.ViewModels
{
    public partial class PloegenPerClubViewModel : BaseViewModel
    {
        [ObservableProperty]
        public string clubOutput;

        [ObservableProperty]
        public ObservableCollection<Club> clubs;

        private readonly string _scheiding = "----------------------------------------";

        private ClubRepository _clubRepository;

        public PloegenPerClubViewModel(ClubRepository clubRepository)
        {
            _clubRepository = clubRepository;
            Title = "Overzicht Ploegen per club";
            ClubsOphalenMetPloegen();
        }

        public void ClubsOphalenMetPloegen()
        {
            var clubs = _clubRepository.ClubsOphalenMetPloegen();
            ClubOutput = string.Empty;

            foreach (var club in clubs)
            {
                ClubOutput += $"{club.Naam}\n";
                ClubOutput += $"{_scheiding}\n";
                club.Ploegen.ToList().ForEach(p =>
                {
                    ClubOutput += p.ToString() + "\n";
                });

                ClubOutput += "\n";
            }
        }
    }
}