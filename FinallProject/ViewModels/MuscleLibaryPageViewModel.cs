
using FinallProject.Models;
using FinallProject.Services;
using System.Collections.ObjectModel;

namespace FinallProject.ViewModels
{
    public class MuscleLibaryPageViewModel : ViewModelBase
    {
        #region Fields

        private ObservableCollection<Muscle> muscles =
            new ObservableCollection<Muscle>();

        private Muscle? selectedMuscle;

        private User currentUser;

        #endregion

        #region Properties

        public ObservableCollection<Muscle> Muscles
        {
            get { return muscles; }
            set
            {
                muscles = value;
                OnPropertyChanged();
            }
        }

        public List<string> BodyParts { get; set; } =
            new List<string>
            {
                "Arms",
                "Chest",
                "Back",
                "Legs",
                "Shoulders",
                "Abs"
            };

        public Muscle? SelectedMuscle
        {
            get { return selectedMuscle; }
            set
            {
                if (selectedMuscle != value)
                {
                    selectedMuscle = value;
                    OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Commands

        public Command AddMuscleCommand { get; }
        public Command DeleteMuscleCommand { get; }
        public Command ClearSelectionCommand { get; }
        public Command SaveChangesCommand { get; }

        #endregion

        #region Constructor

        public MuscleLibaryPageViewModel(User user)
        {
            currentUser = user;

            Muscles = new ObservableCollection<Muscle>(
                currentUser.Muscles ?? new List<Muscle>());

            AddMuscleCommand = new Command(async () => await AddMuscle());
            DeleteMuscleCommand = new Command(async () => await DeleteMuscle());
            ClearSelectionCommand = new Command(ClearSelection);
            SaveChangesCommand = new Command(async () => await SaveChanges());
        }

        #endregion

        #region Methods

        private async Task AddMuscle()
        {
            Muscle newMuscle = new Muscle
            {
                Name = "New Muscle",
                BodyPart = "Arms"
            };

            bool added = await DataRepository.Instance.AddMuscleAsync(
                currentUser,
                newMuscle);

            if (added)
            {
                Muscles.Add(newMuscle);
                SelectedMuscle = newMuscle;
            }
        }

        private async Task DeleteMuscle()
        {
            if (SelectedMuscle == null)
                return;

            Muscle muscleToDelete = SelectedMuscle;

            bool removed = await DataRepository.Instance.RemoveMuscleAsync(
                currentUser,
                muscleToDelete);

            if (removed)
            {
                Muscles.Remove(muscleToDelete);
                SelectedMuscle = null;
            }
        }

        private async Task SaveChanges()
        {
            currentUser.Muscles = Muscles.ToList();

            bool updated = await DataRepository.Instance.UpdateMuscleAsync(
                currentUser);

            if (updated)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Success",
                    "Your muscle changes have been saved.",
                    "OK");
            }
        }

        private void ClearSelection()
        {
            SelectedMuscle = null;
        }

        #endregion
    }
}