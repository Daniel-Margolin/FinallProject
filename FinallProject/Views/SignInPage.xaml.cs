using FinallProject.ViewModels;

namespace FinallProject.Views;
public partial class SignInPage : ContentPage
{
    #region Constructor
    public SignInPage()
    {
        InitializeComponent();
        
        SignInPageViewModel vm = new SignInPageViewModel();
        BindingContext = vm;
    }

    #endregion
}