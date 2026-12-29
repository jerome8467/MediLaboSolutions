namespace Front.Models
{

    /// <summary>
    /// Errors of the login page: one per field (Username, Password) and one general error.
    /// </summary>
    public class LoginErrorViewModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? General { get; set; }
    }
}