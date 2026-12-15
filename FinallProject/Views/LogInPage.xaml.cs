using FinallProject.ViewModels;

namespace FinallProject.Views;

public partial class LogInPage : ContentPage
{
    #region Constructor

    public LogInPage()
    {
        InitializeComponent();

        LogInPageViewModel vm = new LogInPageViewModel();
        BindingContext = vm;
    }

    #endregion
}