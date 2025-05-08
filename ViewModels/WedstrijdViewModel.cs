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
            var result = _wedstrijdRepository.ToevoegenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de wedstrijd", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _wedstrijdRepository.VerwijderenWedstrijd(SelectedWedstrijd.Id);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de wedstrijd", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            var result = _wedstrijdRepository.WijzigenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                RefreshWedstrijden();
                SelectedWedstrijd = new Wedstrijd();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de wedstrijd", "OK");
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