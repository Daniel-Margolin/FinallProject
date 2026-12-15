namespace FinallProject.Views;

public partial class MuscleArea : ContentPage
{
    private Button selectedButton;

    public MuscleArea()
    {
        InitializeComponent();
    }

    private async void OnMuscleClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            // Remove previous highlight
            if (selectedButton != null)
            {
                selectedButton.BackgroundColor = Colors.Transparent;
            }

            // Highlight newly selected muscle
            selectedButton = button;
            selectedButton.BackgroundColor = Color.FromArgb("#80FF0000");

            // Show muscle notification
            string muscleName = button.CommandParameter?.ToString();

            await DisplayAlert(
                "Muscle Selected",
                $"You selected: {muscleName}",
                "OK");
        }
    }
}
