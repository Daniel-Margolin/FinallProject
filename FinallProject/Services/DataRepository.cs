using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using FinallProject.Models;
using AppUser = FinallProject.Models.User;

namespace FinallProject.Services
{
    public class DataRepository
    {
        #region Firebase Configuration

        private const string API_KEY = "AIzaSyAt3C0IjUGH5mLtirV2Qb2bomKD5V1U5RA";
        private const string AUTH_DOMAIN = "muscleupproject-cf885.firebaseapp.com";
        private const string DATABASE_URL = "https://muscleupproject-cf885-default-rtdb.europe-west1.firebasedatabase.app";

        #endregion

        #region Singleton

        private static readonly DataRepository instance = new DataRepository();

        public static DataRepository Instance
        {
            get { return instance; }
        }

        #endregion

        #region Fields

        private FirebaseAuthClient authConnectionClient;
        private FirebaseClient fireBaseConnectionClient;

        public List<AppUser> users { get; set; } = new List<AppUser>();

        public AppUser authUser { get; set; }

        #endregion

        #region Constructor

        private DataRepository()
        {
            var config = new FirebaseAuthConfig()
            {
                ApiKey = API_KEY,
                AuthDomain = AUTH_DOMAIN,

                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },

                UserRepository = new FileUserRepository("appUserData")
            };

            authConnectionClient = new FirebaseAuthClient(config);

            fireBaseConnectionClient = new FirebaseClient(
                DATABASE_URL,
                new FirebaseOptions
                {
                    AuthTokenAsyncFactory = () =>
                        Task.FromResult(
                            authConnectionClient.User?.Credential.IdToken ?? "")
                });
        }

        #endregion

        #region Firebase User Model

        public class FB_User
        {
            public string UserName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string DateBirth { get; set; } = string.Empty;
            public List<Muscle> Muscles { get; set; } = new List<Muscle>();
        }

        #endregion

        #region Load and Save User Data

        private async Task LoadUserDataAsync(string uuid)
        {
            var userData = await fireBaseConnectionClient
                .Child("users")
                .Child(uuid)
                .OnceSingleAsync<FB_User>();

            if (userData == null)
            {
                userData = new FB_User();
            }

            authUser = new AppUser()
            {
                Id = uuid,
                UserName = userData.UserName,
                Email = userData.Email,
                DateBirth = userData.DateBirth,
                Muscles = userData.Muscles ?? new List<Muscle>()
            };
        }

        private async Task SaveUserDataAsync(AppUser user)
        {
            FB_User userData = new FB_User()
            {
                UserName = user.UserName,
                Email = user.Email,
                DateBirth = user.DateBirth,
                Muscles = user.Muscles ?? new List<Muscle>()
            };

            await fireBaseConnectionClient
                .Child("users")
                .Child(user.Id)
                .PutAsync(userData);
        }

        #endregion

        #region Saved Login

        public async Task<bool> HandlesIfTokenIsSavedAsync()
        {
            try
            {
                if (authConnectionClient.User == null)
                    return false;

                string uuid = authConnectionClient.User.Uid;

                await LoadUserDataAsync(uuid);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error loading saved token: {ex.Message}");

                return false;
            }
        }

        #endregion

        #region Login

        public async Task<bool> CheckUserAuthAsync(
            string userNameString,
            string passwordString)
        {
            if (string.IsNullOrWhiteSpace(userNameString) ||
                string.IsNullOrWhiteSpace(passwordString))
            {
                return false;
            }

            try
            {
                var respondAuthUserData =
                    await authConnectionClient.SignInWithEmailAndPasswordAsync(
                        userNameString,
                        passwordString);

                string uuid = respondAuthUserData.User.Uid;

                await LoadUserDataAsync(uuid);

                return true;
            }
            catch (FirebaseAuthException ex)
            {
                string message;

                switch (ex.Reason)
                {
                    case AuthErrorReason.WrongPassword:
                        message = "Incorrect password.";
                        break;

                    case AuthErrorReason.UserNotFound:
                        message = "Incorrect email.";
                        break;

                    default:
                        message = "Authentication failed. Please try again.";
                        break;
                }

                await Application.Current.MainPage.DisplayAlert(
                    "Login Error",
                    message,
                    "OK");

                return false;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Login Error",
                    ex.Message,
                    "OK");

                return false;
            }
        }

        #endregion

        #region Registration

        public async Task<bool> RegisterNewUserAsync(
            string userName,
            string email,
            string password,
            DateTime birthDate)
        {
            try
            {
                var respond =
                    await authConnectionClient.CreateUserWithEmailAndPasswordAsync(
                        email.ToLower(),
                        password);

                string uuid = respond.User.Uid;

                authUser = new AppUser()
                {
                    Id = uuid,
                    UserName = userName,
                    Email = email.ToLower(),
                    DateBirth = birthDate.ToString("yyyy-MM-dd"),
                    Muscles = new List<Muscle>()
                };

                await SaveUserDataAsync(authUser);

                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Registration Error",
                    ex.Message,
                    "OK");

                return false;
            }
        }

        #endregion

        #region Muscle Management

        public async Task<bool> AddMuscleAsync(
            AppUser user,
            Muscle muscle)
        {
            if (user == null || muscle == null)
                return false;

            try
            {
                if (user.Muscles == null)
                    user.Muscles = new List<Muscle>();

                user.Muscles.Add(muscle);

                await SaveUserDataAsync(user);

                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.Message,
                    "OK");

                return false;
            }
        }

        public async Task<bool> RemoveMuscleAsync(
            AppUser user,
            Muscle muscle)
        {
            if (user == null || muscle == null || user.Muscles == null)
                return false;

            try
            {
                int index = user.Muscles.FindIndex(
                    m => ReferenceEquals(m, muscle));

                if (index == -1)
                {
                    index = user.Muscles.FindIndex(
                        m => m.Name == muscle.Name &&
                             m.BodyPart == muscle.BodyPart);
                }

                if (index == -1)
                    return false;

                user.Muscles.RemoveAt(index);

                await SaveUserDataAsync(user);

                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.Message,
                    "OK");

                return false;
            }
        }

        public async Task<bool> UpdateMuscleAsync(AppUser user)
        {
            if (user == null)
                return false;

            try
            {
                await SaveUserDataAsync(user);
                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    $"Could not update muscle: {ex.Message}",
                    "OK");

                return false;
            }
        }

        #endregion

        #region Logout

        public void Logout()
        {
            authUser = null;

            users.Clear();

            authConnectionClient.SignOut();
        }

        #endregion
    }
}