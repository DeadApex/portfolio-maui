namespace ITC2Wedstrijd
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
             //UserAppTheme = AppTheme.Light; //comment dit voor lightmode/darkmode switch
            MainPage = new AppShell();
        }
    }
}
