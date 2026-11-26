using FinallProject.ViewModels;

namespace FinallProject.Views;

public partial class LogInPage : ContentPage
{
    #region Constructor

    public LogInPage()
    {
        LogInPageViewModel vm = new LogInPageViewModel();
        InitializeComponent();
        BindingContext = vm;
    }

    #endregion
}