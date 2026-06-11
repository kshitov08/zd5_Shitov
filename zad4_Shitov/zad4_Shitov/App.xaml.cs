using Xamarin.Forms;

using zad4_Shitov.Views;

namespace zad4_Shitov
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Оборачиваем WelcomePage в NavigationPage
            MainPage = new NavigationPage(new WelcomePage());
        }

        protected override void OnStart() { }
        protected override void OnSleep() { }
        protected override void OnResume() { }
    }
}
