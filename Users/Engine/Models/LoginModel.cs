using System.ComponentModel.DataAnnotations;
using Users.Ressource;
using Users.Ressource.Attribute;

namespace Users.Engine.Models
{
    public class LoginModel
    {
        [Required(ErrorMessageResourceType = typeof(UserModelRessources),
            ErrorMessageResourceName = "UsernameRequired")]
        public string Username { get; set; }

        [PasswordValid]
        public string Password { get; set; }
    }
}
