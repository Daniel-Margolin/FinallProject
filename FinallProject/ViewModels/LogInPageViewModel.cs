using System.Text.RegularExpressions;
using FinallProject.Services;
using System.Windows.Input;

namespace FinallProject.ViewModels
{
    public class LogInPageViewModel : ViewModelBase
    {
        #region Fields

        private string email = string.Empty;
        private string password = string.Empty;

        private string emailError = string.Empty;
        private string passwordError = string.Empty;

        #endregion

        #region Properties

        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => password;
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        public string EmailError
        {
            get => emailError;
            set
            {
                emailError = value;
                OnPropertyChanged();
            }
        }

        public string PasswordError
        {
            get => passwordError;
            set
            {
                passwordError = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public ICommand LogInCommand { get; }
        public ICommand SignInCommand { get; }
        #endregion

        #region Constructor

        public LogInPageViewModel()
        {
            LogInCommand = new Command(async () => await LogIn());
            SignInCommand = new Command(async () => await SignIn());       
        }

        #endregion

        #region Methods


        private async Task LogIn()
        {
            EmailError = "";
            PasswordError = "";

            if (string.IsNullOrWhiteSpace(Email))
            {
                EmailError = "Email can't be empty.";
                return;
            }

            if (!Regex.IsMatch(Email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                EmailError = "Please enter a valid email address.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Password can't be empty.";
                return;
            }

            bool loggedIn = await DataRepository.Instance.CheckUserAuthAsync(
                Email,
                Password);

            if (!loggedIn)
            {
                PasswordError = "Incorrect email or password.";
                return;
            }

            var user = DataRepository.Instance.authUser;

            if (user == null)
                return;

            await Application.Current.MainPage.Navigation.PushAsync(
                new FinallProject.Views.MuscleLibaryPage(user));
        }


        private async Task SignIn()
        {
            await Application.Current.MainPage.Navigation.PushAsync(
                new FinallProject.Views.SignInPage());
        }

        #endregion
    }
}