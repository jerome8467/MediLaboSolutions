using Microsoft.AspNetCore.Identity;

namespace Users.Database.Entity
{
    /// <summary>
    /// User account of the application: the Identity user (username, password hash, id) with the first name and the last name added.
    /// </summary>
    public class UserAccount : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
