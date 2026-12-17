using FinallProject.Models;
using FinallProject.Services;
using FinallProject.ViewModels;

namespace FinallProject.Views;

public partial class MuscleLibaryPage : ContentPage
{
    #region Constructor

    public MuscleLibaryPage(User user)
    {
        MuscleLibaryPageViewModel vm = new MuscleLibaryPageViewModel(user);

        InitializeComponent();

        BindingContext = vm;
    }

    #endregion

    #region Logout

    private async void LogoutButton_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Logout",
            "Are you sure you want to log out?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        DataRepository.Instance.Logout();

        Application.Current.MainPage = new NavigationPage(
            new LogInPage());
    }

    #endregion
}