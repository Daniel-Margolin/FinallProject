using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using FinallProject.Models;
using Newtonsoft.Json;
using FinallProject.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace FinallProject.Services
{
    public class DataRepositorys
    {
        const string API_KEY = "AIzaSyAtc3OIjUGHm5LtirV2Qb2bomKD5V1U5RA"; 
        const string AUTH_DOMAIN = "muscleupproject-cf885.firebaseapp.com"; 
        const string DATABASE_URL = "https://muscleupproject-cf885-default-rtdb.europe-west1.firebasedatabase.app";

        private FirebaseAuthClient authConnectionClient;
        private FirebaseClient fireBaseConnectionClient;
        //private static DataRepository instance = new DataRepository();
        //public static DataRepository Instance { get { return instance; } }

        public List<Muscle> muscles { get; set; }
        public List<FinallProject.Models.User> users { get; set; }
        public FinallProject.Models.User authUser { get; set; }


        public async Task<bool> CheckUserAuthAsync(string userNameString, string passwordString)
        {
            if (userNameString == null || passwordString == null)
            {
                return false;
            }
            try
            {
                var respondAuthUserData = await authConnectionClient.SignInWithEmailAndPasswordAsync(userNameString, passwordString);

                string uuid = respondAuthUserData.User.Uid;
                // נשמור את פרטי היוזר שהתחבר
                authUser = new User() { Id = uuid, Email = userNameString }; // we will fill the rest from the query to the firebase
                                                                             // query firebase database for rest of user properties

                // Reinitialize fireBaseConnectionClient after logout
                if (fireBaseConnectionClient == null)
                {
                    fireBaseConnectionClient =
                      new FirebaseClient(@"https://musicprojmauiyudbet-default-rtdb.europe-west1.firebasedatabase.app/&quot;,
                      new FirebaseOptions
                      {
                          AuthTokenAsyncFactory = () => Task.FromResult(authConnectionClient.User.Credential.IdToken)
                      });
                }

                // נריץ פעולות שנרצה לעשות לאחר החיבור
                // בדוגמא שלי, אני רוצה להוריד את כל פרטי כלי המוזיקה
                await GetInstrumentList(); // can be written like so as well: _ = GetInstrumentList();
                var restOfUserData = await fireBaseConnectionClient
                   .Child("users")
                   .Child(uuid)
                   .OnceSingleAsync<FB_User>();

                    authUser.PName = restOfUserData.PName;
                    authUser.FName = restOfUserData.FName;
                    authUser.BirthDay = restOfUserData.BirthDay;


                    authUser.MainInstrument = instruments.FirstOrDefault(i => i.Id == restOfUserData.MainInstrument);

                    authUser.Instruments = instruments.Where
                      (i => restOfUserData.Instruments != null &&
                      restOfUserData.Instruments.ContainsKey(i.Id)).ToList();


                    // נחזיר לדף ההתחברות שהתחברנו בהצלחה
                    return true;
                }
            catch (FirebaseAuthException ex)
            {
                // לא הצלחנו להתחבר
                string message;
                switch (ex.Reason)
                {
                    case AuthErrorReason.WrongPassword:
                        // כי הסיסמא לקויה
                        message = "Incorrect password.";
                        break;

                    case AuthErrorReason.UserNotFound:
                        // כי היוזר לא נמצא - אצלנו זה המייל
                        message = "Incorrect user name.";
                        break;

                    default:
                        // או משהו אחר, אז נזרוק הודעה כללית
                        message = "Authentication failed. Please try again.";
                        break;
                }
                // נראה הודעה יפה
                await Application.Current.MainPage.DisplayAlert("Login Error", message, "OK");
                // נחזיר לדף ההתחברות שלא התחברנו
                return false;
            }
        }

        public async Task<bool> RegisterNewUserAsync(string email, string password, string fullName, DateTime birthDate)
        {
            try
            {
                // 1: Create a user in Firebase with an Email and Password.
                var respond = await authConnectionClient.CreateUserWithEmailAndPasswordAsync(email.ToLower(), password);
                // 2: User was created and also user is also Logged in
                // 3: We Store the Uid of the user
                authUser = new User()
                {
                    Email = respond.User.Info.Email,
                    Id = respond.User.Uid,
                    PName = fullName,
                    FName = fullName,
                    BirthDay = birthDate
                };
                // 4: Loads all Instruments
                await GetInstrumentList(); // can be written like so as well: _ = GetInstrumentList();
                // 5: We can continue and add more details about the user but this time in the firebase Database
                // Example: saving the full name
                await fireBaseConnectionClient
            .Child("users")
            .Child(authUser.Id)
            .PutAsync(new
            {
                FName = fullName,
                PName = fullName,
                BirthDay = birthDate
            });

                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");
                return false;
            }
        }

        public async Task<List<MusicalInstrument>> GetInstrumentList()
        {
            // this is a kind of cashing - if already loaded then return the list
            if (instruments != null) return instruments;
            // otherwise try loading
            try
            {
                var categoriesFromFB = await fireBaseConnectionClient.Child("musicinstruments").OnceAsync<MusicalInstrument>();
                instruments = categoriesFromFB.Select(fbItm => new MusicalInstrument()
                {
                    Id = fbItm.Key,
                    InstrumentName = fbItm.Object.InstrumentName,
                    Family = fbItm.Object.Family,
                    HasWood = fbItm.Object.HasWood,
                    Image = fbItm.Object.Image
                }).ToList();

                return instruments;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");

                // מחזירים רשימה ריקה, כי זה מה שהפונקציה ביקשה
                return new List<MusicalInstrument>();
            }
        }

        public async Task<List<MusicalInstrument>> GetAuthUserInstruments()
        {
            // פעולה זאת לא חייבת להיות אסינק כי היא מחזירה נתונים מקומיים
            if (authUser.Instruments == null)
                return new List<MusicalInstrument>();
            return authUser.Instruments;
        }

        public async Task<MusicalInstrument> GetAuthUserMainInstrument()
        {
            if (authUser.MainInstrument == null)
                return new MusicalInstrument();

            return authUser.MainInstrument;
        }

        public async Task<bool> SetAuthUserMainInstrument(MusicalInstrument musicalInstrument)

        {
            try
            {
                await fireBaseConnectionClient
                   .Child("users")
                   .Child(authUser.Id)
                   .Child("MainInstrument")
                   .PutAsync(JsonConvert.SerializeObject(musicalInstrument.Id));

                authUser.MainInstrument = musicalInstrument;
                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");
                return false;
            }

        }

        public async Task<bool> RemoveMusicalInstrumentFromUser(MusicalInstrument instrument)
        {
            try
            {
                await fireBaseConnectionClient.Child("users").Child(authUser.Id).Child("Instruments").Child(instrument.Id).DeleteAsync();
                authUser.Instruments.Remove(instrument);
                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");
                return false;
            }

        }

        public async Task<bool> AddMusicalInstrumentToUser(MusicalInstrument instrument)
        {
            if (instrument == null)
                return false;

            if (authUser.Instruments == null)
                authUser.Instruments = new List<MusicalInstrument>();

            var foundInstrument = authUser.Instruments.Contains(instrument);
            if (foundInstrument)
                return false;



            try
            {
                await fireBaseConnectionClient
                    .Child("users")
                    .Child(authUser.Id)
                    .Child("Instruments")
                    .Child(instrument.Id)
                    .PutAsync("true");

                authUser.Instruments.Add(instrument);
                return true;
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");
                return false;
            }
        }

        public void Logout()
        {
            authUser = null;
            instruments = null;
            users = null;
            bands = null;

            // Sign out from Firebase and clear the saved token
            authConnectionClient.SignOut();

            // Also delete the saved user file to ensure token is completely removed
            try
            {
                var userFile = Path.Combine(FileSystem.AppDataDirectory, "appUserData");
                if (File.Exists(userFile))
                {
                    File.Delete(userFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting user file: {ex.Message}");
            }

            fireBaseConnectionClient = null;
        }

        public class FB_Band
        {
            public string Name { get; set; } = string.Empty;
            public string BandManager { get; set; } = string.Empty;
            public Dictionary<string, Dictionary<string, string>>? MusicianPlayers { get; set; }
        }

        public async Task<List<Band>> GetAuthUserBands()
        {
            try
            {
                List<Band> bands = new List<Band>();

                var fbBandList = await fireBaseConnectionClient.Child("bands").OnceAsync<FB_Band>();
                foreach (var item in fbBandList)
                {
                    string bandId = item.Key;
                    FB_Band band = item.Object;
                    string bandName = band.Name;
                    string bandManager = band.BandManager;
                    List<MusicianInBand> musicianInBands = new List<MusicianInBand>();
                    if (band.MusicianPlayers != null)
                    {
                        foreach (var member in band.MusicianPlayers)
                        {
                            Dictionary<string, string> fields = member.Value;

                            string playerName = fields.TryGetValue("Name", out var n) ? n : string.Empty;
                            string instrumentId = fields.TryGetValue("Instrument", out var inst) ? inst : string.Empty;
                            MusicalInstrument? memberInstrument = instruments != null ? instruments.FirstOrDefault(inst => inst.Id == instrumentId) : null;
                            musicianInBands.Add(new MusicianInBand()
                            {
                                MemberName = playerName,
                                MemberInstrument = memberInstrument
                            }
                            );
                        }
                    }
                    bands.Add(new Band() { MemberName = bandName, Id = bandId, BandManager = bandManager, MusicianPlayers = musicianInBands });
                }

                return bands;

            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Login Error", ex.Message, "OK");
                return new List<Band>();
            }

        }



        //#region Fields

        //private static readonly List<Muscle> musclesList = new List<Muscle>();

        //private static readonly List<User> usersList = new List<User>();

        //#endregion

        //#region Methods

        //public static void FillFakeData()
        //{
        //    // Create the central muscle list.

        //    musclesList.Add(new Muscle { Name = "Biceps", BodyPart = "Arms" });
        //    musclesList.Add(new Muscle { Name = "Triceps", BodyPart = "Arms" });
        //    musclesList.Add(new Muscle { Name = "Chest", BodyPart = "Chest" });
        //    musclesList.Add(new Muscle { Name = "Quadriceps", BodyPart = "Legs" });
        //    musclesList.Add(new Muscle { Name = "Hamstrings", BodyPart = "Legs" });
        //    musclesList.Add(new Muscle { Name = "Latissimus dorsi", BodyPart = "Back" });

        //    // Create users and assign their muscles.

        //    usersList.Add(new User
        //    {
        //        UserName = "Daniel",
        //        Password = "Daniel123",
        //        Email = "daniel@gmail.com",
        //        DateBirth = "2008-05-12",

        //        Muscles = new List<Muscle>
        //        {
        //            musclesList[0],
        //            musclesList[1],
        //            musclesList[2]
        //        }
        //    });

        //    usersList.Add(new User
        //    {
        //        UserName = "John",
        //        Password = "John123",
        //        Email = "john@gmail.com",
        //        DateBirth = "2007-08-20",

        //        Muscles = new List<Muscle>
        //        {
        //            musclesList[3],
        //            musclesList[4]
        //        }
        //    });

        //    usersList.Add(new User
        //    {
        //        UserName = "Michael",
        //        Password = "Michael123",
        //        Email = "michael@gmail.com",
        //        DateBirth = "2006-11-03",

        //        Muscles = new List<Muscle>
        //        {
        //            musclesList[5]
        //        }
        //    });
        //}

        //public static async Task<bool> AddUserAsync(User user)
        //{
        //    await Task.Delay(100);

        //    if (usersList.Any(u =>
        //        u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        //    {
        //        return false;
        //    }

        //    usersList.Add(user);
        //    return true;
        //}

        //public static async Task<User?> FindUserAsync(string email, string password)
        //{
        //    await Task.Delay(100);

        //    return usersList.FirstOrDefault(u =>
        //        u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
        //        && u.Password == password);
        //}

        //public static async Task<bool> EmailExistsAsync(string email)
        //{
        //    await Task.Delay(100);

        //    return usersList.Any(u =>
        //        u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        //}

        //// Add a muscle to a specific user's list.

        //public static async Task AddMuscleAsync(User user, Muscle muscle)
        //{
        //    await Task.Delay(100);

        //    user.Muscles.Add(muscle);
        //}

        //// Remove a muscle from a specific user's list.

        //public static async Task<bool> RemoveMuscleAsync(User user, Muscle muscle)
        //{
        //    await Task.Delay(100);

        //    return user.Muscles.Remove(muscle);
        //}

        //#endregion
    }
}