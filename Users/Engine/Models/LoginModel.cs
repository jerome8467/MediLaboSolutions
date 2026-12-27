using System.ComponentModel.DataAnnotations;
using Users.Ressource;
using Users.Attribute;

namespace Users.Engine.Models
{
    /// <summary>
    /// Credentials sent by the Front to log in.
    /// </summary>
    public class LoginModel
    {
        [Required(ErrorMessageResourceType = typeof(UserRessource),
            ErrorMessageResourceName = "UsernameRequired")]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Validation attribute for the password: required, at least 8 characters, one uppercase letter, one digit and one symbol.
        /// </summary>
        [PasswordValid]
        public string Password { get; set; } = string.Empty;
    }
}
