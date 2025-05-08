namespace ITC2Wedstrijd
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //beheer
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(CategoriePage), typeof(CategoriePage));
            Routing.RegisterRoute(nameof(ClubPage), typeof(ClubPage));
            Routing.RegisterRoute(nameof(SportPage), typeof(SportPage));
            Routing.RegisterRoute(nameof(SpelerPage), typeof(SpelerPage));
            Routing.RegisterRoute(nameof(PloegPage), typeof(PloegPage));
            Routing.RegisterRoute(nameof(WedstrijdPage), typeof(WedstrijdPage));
            Routing.RegisterRoute(nameof(TrainerToewijzenPage), typeof(TrainerToewijzenPage));
            Routing.RegisterRoute(nameof(ToewijzenPage), typeof(ToewijzenPage));

            //overzichten
            Routing.RegisterRoute(nameof(BelgianTeamsPage), typeof(BelgianTeamsPage));
            Routing.RegisterRoute(nameof(PloegenPerClubPage), typeof(PloegenPerClubPage));
            Routing.RegisterRoute(nameof(SpelersPerPloegPage), typeof(SpelersPerPloegPage));
            Routing.RegisterRoute(nameof(WedstrijdOverzichtPage), typeof(WedstrijdOverzichtPage));
        }
        private void OnToggleThemeClicked(object sender, EventArgs e) //thx copilot XD
        {
            // Toggle between Light and Dark themes
            App.Current.UserAppTheme = App.Current.UserAppTheme == AppTheme.Light
                ? AppTheme.Dark
                : AppTheme.Light;

            // Optionally, provide feedback to the user
            var currentTheme = App.Current.UserAppTheme == AppTheme.Light ? "Light" : "Dark";
        }
    }
}
