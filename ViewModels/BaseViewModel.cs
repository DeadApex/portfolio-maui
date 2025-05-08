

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

        protected bool Validate(params(bool isInvalid, string message)[] validations)
        {
            ErrorMessage = string.Empty;
            var errors = validations.Where(v => v.isInvalid).Select(v => v.message);
            if (errors.Any())
            {
                ErrorMessage = string.Join(Environment.NewLine, errors);
                return false;
            }

            return true;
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