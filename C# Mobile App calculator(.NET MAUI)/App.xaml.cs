namespace C__Mobile_App_calculator_.NET_MAUI_
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //MainPage = new AppShell();
            MainPage = new CalculatorPage();
        }
    }
}
