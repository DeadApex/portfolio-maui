namespace ITC2Wedstrijd.Views;

public partial class BelgianTeamsPage : ContentPage
{
	public BelgianTeamsPage(BelgianTeamsViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}