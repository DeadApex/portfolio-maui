using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;

        [ObservableProperty]
        public ObservableCollection<Ploeg> ploeg;

        [ObservableProperty]
        public Wedstrijd selectedWedstrijd;

        [ObservableProperty]
        private string actieLabel = "Nieuwe wedstrijd toevoegen";

        private WedstrijdRepository _wedstrijdRepository;
        private PloegRepository _ploegRepository;

        public WedstrijdViewModel(WedstrijdRepository wedstrijdRepository, PloegRepository ploegRepository)
        {
            _wedstrijdRepository = wedstrijdRepository;
            _ploegRepository = ploegRepository;

            RefreshWedstrijden();

            Ploeg = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());

            SelectedWedstrijd = new Wedstrijd();
            SelectedWedstrijd.Datum = DateTime.Now;
            Title = "Wedstrijden";
        }

        [RelayCommand]
        public void Toevoegen()
        {
            bool isValid = Validate(
                (() => !string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg1?.Naam), "Ploeg 1 moet geselecteerd zijn."),
                (() => !string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg2?.Naam), "Ploeg 2 moet geselecteerd zijn."),
                (() =>
                    string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg1?.Naam) ||
                    string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg2?.Naam) ||
                    SelectedWedstrijd.Ploeg1?.Naam != SelectedWedstrijd.Ploeg2?.Naam,
                    "Ploeg 1 en Ploeg 2 mogen niet hetzelfde zijn."
                ),
                (() => SelectedWedstrijd.UitslagPloeg1 >= 0, "De uitslag van Ploeg 1 moet een positief getal zijn."),
                (() => SelectedWedstrijd.UitslagPloeg2 >= 0, "De uitslag van Ploeg 2 moet een positief getal zijn.")
            );

            if (!isValid)
            {
                return;
            }

            var existingMatch = _wedstrijdRepository
                .OphalenWedstrijdenMetPloegen()
                .FirstOrDefault(w =>
                    w.Ploeg1?.Naam == SelectedWedstrijd.Ploeg1?.Naam &&
                    w.Ploeg2?.Naam == SelectedWedstrijd.Ploeg2?.Naam &&
                    w.Datum.Date == SelectedWedstrijd.Datum.Date
                );

            if (existingMatch != null)
            {
                ErrorMessage = "Deze wedstrijd bestaat al.";
                return;
            }

            var result = _wedstrijdRepository.ToevoegenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het toevoegen van de wedstrijd.";
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            bool isValid = Validate(
                (() => SelectedWedstrijd != null && SelectedWedstrijd.Id > 0, "Selecteer een geldige wedstrijd om te verwijderen.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _wedstrijdRepository.VerwijderenWedstrijd(SelectedWedstrijd.Id);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het verwijderen van de wedstrijd.";
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            bool isValid = Validate(
                (() => SelectedWedstrijd != null && SelectedWedstrijd.Id > 0, "Selecteer een geldige wedstrijd om te wijzigen."),
                (() => !string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg1?.Naam), "Ploeg 1 moet geselecteerd zijn."),
                (() => !string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg2?.Naam), "Ploeg 2 moet geselecteerd zijn."),
                (() =>
                    string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg1?.Naam) ||
                    string.IsNullOrWhiteSpace(SelectedWedstrijd.Ploeg2?.Naam) ||
                    SelectedWedstrijd.Ploeg1?.Naam != SelectedWedstrijd.Ploeg2?.Naam,
                    "Ploeg 1 en Ploeg 2 mogen niet hetzelfde zijn."
                ),
                (() => SelectedWedstrijd.UitslagPloeg1 >= 0, "De uitslag van Ploeg 1 moet een positief getal zijn."),
                (() => SelectedWedstrijd.UitslagPloeg2 >= 0, "De uitslag van Ploeg 2 moet een positief getal zijn.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _wedstrijdRepository.WijzigenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het wijzigen van de wedstrijd.";
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedWedstrijd = new Wedstrijd();
        }

        partial void OnSelectedWedstrijdChanged(Wedstrijd value)
        {
            if (value == null) return;

            ActieLabel = value.Id == 0 ? "Nieuwe wedstrijd toevoegen" : "Wedstrijd wijzigen";

            if (value.Id == 0)
            {
                SelectedWedstrijd.Datum = DateTime.Now;
            }
        }

        private void RefreshWedstrijden()
        {
            Wedstrijden = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.OphalenWedstrijdenMetPloegen());
        }
    }
}