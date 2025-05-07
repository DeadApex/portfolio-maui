namespace ITC2Wedstrijd.Views;

public partial class PloegenPerClubPage : ContentPage
{
	public PloegenPerClubPage(PloegenPerClubViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}