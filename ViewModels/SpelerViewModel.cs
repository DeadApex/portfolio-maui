

namespace ITC2Wedstrijd.ViewModels
{
    public partial class SpelerViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Speler> speler;

        private SpelerRepository _spelerRepository;

        [ObservableProperty]
        private Array geslacht;

        [ObservableProperty]
        public Speler selectedSpeler;
        public SpelerViewModel(SpelerRepository spelerRepository)
        {
            _spelerRepository = spelerRepository;
            RefreshCategorie();
            Geslacht = typeof(Geslacht).GetEnumValues();
            selectedSpeler = new Speler();
            Title = "Speler";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe speler toevoegen";

        partial void OnSelectedSpelerChanged(Speler value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe speler toevoegen";
            }
            else
            {
                ActieLabel = "Speler wijzigen";
            }
        }


        private void RefreshCategorie()
        {
            Speler = new ObservableCollection<Speler>(_spelerRepository.SpelerOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            bool isValid = Validate(
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Voornaam), "De voornaam van de speler moet ingevuld zijn."),
                (() => SelectedSpeler.Voornaam != null && SelectedSpeler.Voornaam.Length <= 50, "De voornaam van de speler mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Naam), "De achternaam van de speler moet ingevuld zijn."),
                (() => SelectedSpeler.Naam != null && SelectedSpeler.Naam.Length <= 50, "De achternaam van de speler mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Straat), "De straat moet ingevuld zijn."),
                (() => SelectedSpeler.Straat != null && SelectedSpeler.Straat.Length <= 50, "De straat mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Huisnummer), "Het huisnummer moet ingevuld zijn."),
                (() => SelectedSpeler.Huisnummer != null && SelectedSpeler.Huisnummer.Length <= 50, "Het huisnummer mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Postcode), "De postcode moet ingevuld zijn."),
                (() => SelectedSpeler.Postcode != null && SelectedSpeler.Postcode.Length <= 50, "De postcode mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Gemeente), "De gemeente moet ingevuld zijn."),
                (() => SelectedSpeler.Gemeente != null && SelectedSpeler.Gemeente.Length <= 50, "De gemeente mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Land), "Het land moet ingevuld zijn."),
                (() => SelectedSpeler.Land != null && SelectedSpeler.Land.Length <= 50, "Het land mag niet langer zijn dan 50 tekens."),
                (() => SelectedSpeler.Geboortedatum != default, "De geboortedatum moet ingevuld zijn."),
                (() => SelectedSpeler.Geslacht != default, "Het geslacht moet geselecteerd zijn."),
                (() => SelectedSpeler.Ploeg != null, "De ploeg moet geselecteerd zijn.")
            );

            if (!isValid)
            {
                return;
            }

            var existingSpeler = _spelerRepository
                .SpelerOphalen()
                .FirstOrDefault(s =>
                    s.Voornaam.Equals(SelectedSpeler.Voornaam, StringComparison.OrdinalIgnoreCase) &&
                    s.Naam.Equals(SelectedSpeler.Naam, StringComparison.OrdinalIgnoreCase) &&
                    s.Geboortedatum.Date == SelectedSpeler.Geboortedatum.Date);

            if (existingSpeler != null)
            {
                ErrorMessage = "Deze speler bestaat al.";
                return;
            }

            var result = _spelerRepository.ToevoegenSpeler(SelectedSpeler);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het toevoegen van de speler.";
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            bool isValid = Validate(
                (() => SelectedSpeler != null && SelectedSpeler.Id > 0, "Selecteer een geldige speler om te wijzigen."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Voornaam), "De voornaam van de speler moet ingevuld zijn."),
                (() => SelectedSpeler.Voornaam != null && SelectedSpeler.Voornaam.Length <= 50, "De voornaam van de speler mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Naam), "De achternaam van de speler moet ingevuld zijn."),
                (() => SelectedSpeler.Naam != null && SelectedSpeler.Naam.Length <= 50, "De achternaam van de speler mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Straat), "De straat moet ingevuld zijn."),
                (() => SelectedSpeler.Straat != null && SelectedSpeler.Straat.Length <= 50, "De straat mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Huisnummer), "Het huisnummer moet ingevuld zijn."),
                (() => SelectedSpeler.Huisnummer != null && SelectedSpeler.Huisnummer.Length <= 50, "Het huisnummer mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Postcode), "De postcode moet ingevuld zijn."),
                (() => SelectedSpeler.Postcode != null && SelectedSpeler.Postcode.Length <= 50, "De postcode mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Gemeente), "De gemeente moet ingevuld zijn."),
                (() => SelectedSpeler.Gemeente != null && SelectedSpeler.Gemeente.Length <= 50, "De gemeente mag niet langer zijn dan 50 tekens."),
                (() => !string.IsNullOrWhiteSpace(SelectedSpeler.Land), "Het land moet ingevuld zijn."),
                (() => SelectedSpeler.Land != null && SelectedSpeler.Land.Length <= 50, "Het land mag niet langer zijn dan 50 tekens."),
                (() => SelectedSpeler.Geboortedatum != default, "De geboortedatum moet ingevuld zijn."),
                (() => SelectedSpeler.Geslacht != default, "Het geslacht moet geselecteerd zijn."),
                (() => SelectedSpeler.Ploeg != null, "De ploeg moet geselecteerd zijn.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _spelerRepository.WijzigenSpeler(SelectedSpeler);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het wijzigen van de speler.";
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            bool isValid = Validate(
                (() => SelectedSpeler != null && SelectedSpeler.Id > 0, "Selecteer een geldige speler om te verwijderen.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _spelerRepository.VerwijderenSpeler(SelectedSpeler.Id);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het verwijderen van de speler.";
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSpeler = new Speler();
        }
    }
}