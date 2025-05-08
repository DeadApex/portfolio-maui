using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;

        private IWedstrijdRepository _wedstrijdRepository;

        public WedstrijdViewModel(WedstrijdRepository wedstrijdRepository)
        {
            _wedstrijdRepository = wedstrijdRepository;
            RefreshWedstijden();
            Title = "Wedstrijden";
        }

        private void RefreshWedstijden()
        {
            Wedstrijden = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.OphalenWedstrijdenMetPloegen());    
        }
    }
}