namespace ITC2Wedstrijd.Views;

public partial class SpelersPerPloegPage : ContentPage
{
	public SpelersPerPloegPage(SpelersPerPloegViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}