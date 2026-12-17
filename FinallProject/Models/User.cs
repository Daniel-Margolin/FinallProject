namespace FinallProject.Models
{
    public class User
    {
        #region Properties

        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DateBirth { get; set; } = string.Empty;

        public List<Muscle> Muscles { get; set; } = new List<Muscle>();

        #endregion
    }
}