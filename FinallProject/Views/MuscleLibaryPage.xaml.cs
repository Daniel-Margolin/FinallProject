using FinallProject.Models;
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
}