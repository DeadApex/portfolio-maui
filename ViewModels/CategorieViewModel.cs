


using System.Globalization;
using System.Numerics;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class CategorieViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Categorie> categorie;

        private ICategorieRepository _categorieRepository;

        [ObservableProperty]
        private Array categorieType;

        [ObservableProperty]
        public Categorie selectedCategorie;
        public CategorieViewModel(CategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
            RefreshCategorie();
            CategorieType = typeof(CategorieType).GetEnumValues();
            selectedCategorie = new Categorie();
            Title = "Categorie";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe categorie toevoegen";

        partial void OnSelectedCategorieChanged(Categorie value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe categorie toevoegen";
            }
            else
            {
                ActieLabel = "Categorie wijzigen";
            }
        }


        private void RefreshCategorie()
        {
            Categorie = new ObservableCollection<Categorie>(_categorieRepository.CategorieOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            bool isValid = Validate(
                (() => !string.IsNullOrWhiteSpace(SelectedCategorie.Naam), "De naam van de categorie moet ingevuld zijn."),
                (() => SelectedCategorie.Naam != null && SelectedCategorie.Naam.Length <= 50, "De naam van de categorie mag niet langer zijn dan 50 tekens."),
                (() => SelectedCategorie.MinLeeftijd >= 0, "De minimale leeftijd moet een positief getal zijn."),
                (() => SelectedCategorie.MaxLeeftijd >= SelectedCategorie.MinLeeftijd, "De maximale leeftijd moet groter of gelijk zijn aan de minimale leeftijd.")
            );

            if (!isValid)
            {
                return;
            }

            var existingCategorie = _categorieRepository
                .CategorieOphalen()
                .FirstOrDefault(c => c.Naam.Equals(SelectedCategorie.Naam, StringComparison.OrdinalIgnoreCase));

            if (existingCategorie != null)
            {
                ErrorMessage = "Deze categorie bestaat al.";
                return;
            }

            var result = _categorieRepository.ToevoegenCategorie(SelectedCategorie);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het toevoegen van de categorie.";
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            bool isValid = Validate(
                (() => SelectedCategorie != null && SelectedCategorie.Id > 0, "Selecteer een geldige categorie om te wijzigen."),
                (() => !string.IsNullOrWhiteSpace(SelectedCategorie.Naam), "De naam van de categorie moet ingevuld zijn."),
                (() => SelectedCategorie.Naam != null && SelectedCategorie.Naam.Length <= 50, "De naam van de categorie mag niet langer zijn dan 50 tekens."),
                (() => SelectedCategorie.MinLeeftijd >= 0, "De minimale leeftijd moet een positief getal zijn."),
                (() => SelectedCategorie.MaxLeeftijd >= SelectedCategorie.MinLeeftijd, "De maximale leeftijd moet groter of gelijk zijn aan de minimale leeftijd.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _categorieRepository.WijzigenCategorie(SelectedCategorie);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het wijzigen van de categorie.";
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            bool isValid = Validate(
                (() => SelectedCategorie != null && SelectedCategorie.Id > 0, "Selecteer een geldige categorie om te verwijderen.")
            );

            if (!isValid)
            {
                return;
            }

            var result = _categorieRepository.VerwijderenCategorie(SelectedCategorie.Id);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
            }
            else
            {
                ErrorMessage = "Er is een fout opgetreden bij het verwijderen van de categorie.";
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedCategorie = new Categorie();
        }
    }
}