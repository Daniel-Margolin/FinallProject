using FinallProject.Services;
using FinallProject.Views;

namespace FinallProject
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            DataRepository.FillFakeData();

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new LogInPage()));
        }
    }
}