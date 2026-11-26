using FinallProject.ViewModels;

namespace FinallProject.Views;
public partial class SignInPage : ContentPage
{
    #region Constructor
    public SignInPage()
    {
        SignInPageViewModel vm = new SignInPageViewModel();
        InitializeComponent();
        BindingContext = vm;
    }

    #endregion
}