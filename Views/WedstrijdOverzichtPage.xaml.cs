namespace ITC2Wedstrijd.Views;

public partial class WedstrijdOverzichtPage : ContentPage
{
	public WedstrijdOverzichtPage(WedstrijdOverzichtViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}