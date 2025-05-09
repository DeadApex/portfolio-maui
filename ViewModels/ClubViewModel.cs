
namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Club> club;

        private IClubRepository _clubRepository;

        [ObservableProperty]
        public Club selectedClub;
        public ClubViewModel(ClubRepository clubRepository)
        {
            _clubRepository = clubRepository;
            RefreshClub();
            SelectedClub = new Club();
            Title = "Club";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe club toevoegen";

        partial void OnSelectedClubChanged(Club value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe club toevoegen";
            }
            else
            {
                ActieLabel = "Club wijzigen";
            }
        }


        private void RefreshClub()
        {
            Club = new ObservableCollection<Club>(_clubRepository.ClubOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            bool isValid = Validate(
                (() => !string.IsNullOrWhiteSpace(SelectedClub.Naam), "De naam van de club moet ingevuld zijn."),
                (() => SelectedClub.Naam != null && SelectedClub.Naam.Length <= 50, "De naam van de club mag niet langer zijn dan 50 tekens.")
            );

            if (!isValid)
            {
                return;
            }

            var existingClub = _clubRepository
                .ClubOphalen()
                .FirstOrDefault(c => c.Naam.Equals(SelectedClub.Naam, StringComparison.OrdinalIgnoreCase));

            if (existingClub != null)
            {
                ErrorMessage = "Deze club bestaat al.";
                return;
            }

            var result = _clubRepository.ToevoegenClub(SelectedClub);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het toevoegen van de club.";
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            bool isValid = Validate(
                (() => SelectedClub != null && SelectedClub.Id > 0, "Selecteer een geldige club om te wijzigen."),
                (() => !string.IsNullOrWhiteSpace(SelectedClub.Naam), "De naam van de club moet ingevuld zijn."),
                (() => SelectedClub.Naam != null && SelectedClub.Naam.Length <= 50, "De naam van de club mag niet langer zijn dan 50 tekens.")
            );

            if (!isValid)
            {
                return;
            }

            var existingClub = _clubRepository
                .ClubOphalen()
                .FirstOrDefault(c => c.Naam.Equals(SelectedClub.Naam, StringComparison.OrdinalIgnoreCase) && c.Id != SelectedClub.Id);

            if (existingClub != null)
            {
                ErrorMessage = "Een andere club met dezelfde naam bestaat al.";
                return;
            }

            var result = _clubRepository.WijzigenClub(SelectedClub);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het wijzigen van de club.";
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            bool isValid = Validate(
                (() => SelectedClub != null && SelectedClub.Id > 0, "Selecteer een geldige club om te verwijderen.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _clubRepository.VerwijderenClub(SelectedClub.Id);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het verwijderen van de club.";
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedClub = new Club();
        }
    }
}