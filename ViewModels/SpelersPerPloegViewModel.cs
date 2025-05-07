namespace ITC2Wedstrijd.ViewModels
{
    public partial class SpelersPerPloegViewModel : BaseViewModel
    {
        [ObservableProperty]
        public string spelerOutput;

        private readonly string _scheiding = "----------------------------------------";
        private PloegRepository _ploegRepository;

        public SpelersPerPloegViewModel(SpelerRepository spelerRepository, PloegRepository ploegRepository)
        {
            _ploegRepository = ploegRepository;
            Title = "Overzicht Spelers per ploeg";
            PloegenOphalenMetSpelers();
        }

        public void PloegenOphalenMetSpelers()
        {
            var ploegen = _ploegRepository.PloegenOphalenMetSpelers();
            SpelerOutput = string.Empty;

            foreach (var ploeg in ploegen)
            {
                SpelerOutput += $"{ploeg.Naam}\n";
                SpelerOutput += $"{_scheiding}\n";
                ploeg.Spelers.ToList().ForEach(s =>
                {
                    SpelerOutput += "- " + s.ToString() + "\n";
                });

                SpelerOutput += "\n";
            }
        }
    }
}