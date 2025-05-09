namespace ITC2Wedstrijd.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public bool IsNotBusy => !isBusy;

        protected bool Validate(params (Func<bool> condition, string errorMessage)[] validations)
        {
            ErrorMessage = string.Empty;

            var errors = validations
                .Where(v => !v.condition())
                .Select(v => v.errorMessage)
                .ToList();

            ErrorMessage = string.Join(Environment.NewLine, errors);
            return !errors.Any();
        }

        [RelayCommand]
        public static async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
        [RelayCommand]
        public static async Task GoToClubAsync()
        {
            await Shell.Current.GoToAsync(nameof(ClubPage));
        }
        [RelayCommand]
        public static async Task GoToWedstrijdAsync()
        {
            await Shell.Current.GoToAsync(nameof(WedstrijdPage));
        }
        [RelayCommand]
        public static async Task GoToCategorieAsync()
        {
            await Shell.Current.GoToAsync(nameof(CategoriePage));
        }
        [RelayCommand]
        public static async Task GoToSportAsync()
        {
            await Shell.Current.GoToAsync(nameof(SportPage));
        }
        [RelayCommand]
        public static async Task GoToSpelerAsync()
        {
            await Shell.Current.GoToAsync(nameof(SpelerPage));
        }
        [RelayCommand]
        public static async Task GoToPloegAsync()
        {
            await Shell.Current.GoToAsync(nameof(PloegPage));
        }
    }
}