

using ITC2Wedstrijd.Data.Repository;

namespace ITC2Wedstrijd.ViewModels
{
    [QueryProperty(nameof(Ploeg), "Ploeg")]
    public partial class TrainerToewijzenViewModel : BaseViewModel
    {
        [ObservableProperty]
        Ploeg ploeg;

        [ObservableProperty]
        public ObservableCollection<Trainer> beschikbareTrainer;


        [ObservableProperty]
        public ObservableCollection<Trainer> trainerInPloeg;

        private TrainerPloegRepository _trainerPloegRepository;

        public Trainer ItemBeingDragged;

        public TrainerToewijzenViewModel(TrainerPloegRepository trainerPloegRepository)
        {
            _trainerPloegRepository = trainerPloegRepository;
        }

        public void BeschikbareTrainerOphalen()
        {
            BeschikbareTrainer = new ObservableCollection<Trainer>(_trainerPloegRepository.BeschikbareTrainerOphalen(Ploeg));
        }
        public void TrainerInPloegOphalen()
        {
            TrainerInPloeg = new ObservableCollection<Trainer>(_trainerPloegRepository.TrainerInPloegOphalen(Ploeg));
        }
        partial void OnPloegChanged(Ploeg value)
        {
            Title = "Trainers toewijzen aan " + value.Naam;
            BeschikbareTrainerOphalen();
            TrainerInPloegOphalen();
        }

        [RelayCommand]
        private void DragStarted(Trainer trainer)
        {
            ItemBeingDragged = trainer;
        }

        [RelayCommand]
        public void TrainerInPloegPlaatsen()
        {
            var result = _trainerPloegRepository.TrainerInPloegPlaatsen(ItemBeingDragged, Ploeg);

            if (result)
            {
                BeschikbareTrainerOphalen();
                TrainerInPloegOphalen();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de trainer aan de ploeg", "OK");
            }
        }

        [RelayCommand]
        public async Task TrainerUitPloegHalen()
        {
            var result = _trainerPloegRepository.TrainerUitPloegHalen(ItemBeingDragged, Ploeg);

            if (result)
            {
                BeschikbareTrainerOphalen();
                TrainerInPloegOphalen();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de trainer uit de ploeg", "OK");
            }
        }
    }
}