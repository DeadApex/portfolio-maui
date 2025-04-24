namespace ITC2Wedstrijd.Views;

public partial class WedstrijdPage : ContentPage
{
	public WedstrijdPage(WedstrijdViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}