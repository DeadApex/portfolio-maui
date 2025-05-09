
namespace ITC2Wedstrijd.ViewModels
{
    public partial class SportViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Sport> sport;

        private ISportRepository _sportRepository;

        [ObservableProperty]
        public Sport selectedSport;
        public SportViewModel(SportRepository sportRepository)
        {
            _sportRepository = sportRepository;
            RefreshSport();
            SelectedSport = new Sport();
            Title = "Sport";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe sport toevoegen";

        partial void OnSelectedSportChanged(Sport value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe sport toevoegen";
            }
            else
            {
                ActieLabel = "Sport wijzigen";
            }
        }


        private void RefreshSport()
        {
            Sport = new ObservableCollection<Sport>(_sportRepository.SportOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            bool isValid = Validate(
                (() => !string.IsNullOrWhiteSpace(SelectedSport.Naam), "De naam van de sport moet ingevuld zijn."),
                (() => SelectedSport.Naam != null && SelectedSport.Naam.Length <= 50, "De naam van de sport mag niet langer zijn dan 50 tekens.")
            );

            if (!isValid)
            {
                return;
            }

            var existingSport = _sportRepository
                .SportOphalen()
                .FirstOrDefault(s => s.Naam.Equals(SelectedSport.Naam, StringComparison.OrdinalIgnoreCase));

            if (existingSport != null)
            {
                ErrorMessage = "Deze sport bestaat al.";
                return;
            }

            var result = _sportRepository.ToevoegenSport(SelectedSport);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het toevoegen van de sport.";
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            bool isValid = Validate(
                (() => SelectedSport != null && SelectedSport.Id > 0, "Selecteer een geldige sport om te wijzigen."),
                (() => !string.IsNullOrWhiteSpace(SelectedSport.Naam), "De naam van de sport moet ingevuld zijn."),
                (() => SelectedSport.Naam != null && SelectedSport.Naam.Length <= 50, "De naam van de sport mag niet langer zijn dan 50 tekens.")
            );

            if (!isValid)
            {
                return;
            }

            var existingSport = _sportRepository
                .SportOphalen()
                .FirstOrDefault(s => s.Naam.Equals(SelectedSport.Naam, StringComparison.OrdinalIgnoreCase) && s.Id != SelectedSport.Id);

            if (existingSport != null)
            {
                ErrorMessage = "Een andere sport met dezelfde naam bestaat al.";
                return;
            }

            var result = _sportRepository.WijzigenSport(SelectedSport);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het wijzigen van de sport.";
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            bool isValid = Validate(
                (() => SelectedSport != null && SelectedSport.Id > 0, "Selecteer een geldige sport om te verwijderen.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _sportRepository.VerwijderenSport(SelectedSport.Id);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het verwijderen van de sport.";
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSport = new Sport();
        }
    }
}