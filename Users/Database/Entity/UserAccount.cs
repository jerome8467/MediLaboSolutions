using Microsoft.AspNetCore.Identity;

namespace Users.Database.Entity
{
    public class UserAccount : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
