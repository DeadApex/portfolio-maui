namespace ITC2Wedstrijd.Views;

public partial class TrainerToewijzenPage : ContentPage
{
	public TrainerToewijzenPage(TrainerToewijzenViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}