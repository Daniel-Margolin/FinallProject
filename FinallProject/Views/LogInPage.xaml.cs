using FinallProject.Services;
using FinallProject.ViewModels;

namespace FinallProject.Views;

public partial class LogInPage : ContentPage
{
    private bool hasCheckedSavedLogin = false;

    public LogInPage()
    {
        InitializeComponent();

        LogInPageViewModel vm = new LogInPageViewModel();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (hasCheckedSavedLogin)
            return;

        hasCheckedSavedLogin = true;

        bool loggedIn =
            await DataRepository.Instance.HandlesIfTokenIsSavedAsync();

        if (loggedIn && DataRepository.Instance.authUser != null)
        {
            await Navigation.PushAsync(
                new MuscleLibaryPage(DataRepository.Instance.authUser));
        }
    }
}
