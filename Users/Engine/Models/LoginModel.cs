using System.ComponentModel.DataAnnotations;
using Users.Ressource;
using Users.Attribute;

namespace Users.Engine.Models
{
    public class LoginModel
    {
        [Required(ErrorMessageResourceType = typeof(UserRessource),
            ErrorMessageResourceName = "UsernameRequired")]
        public string Username { get; set; }

        [PasswordValid]
        public string Password { get; set; }
    }
}
