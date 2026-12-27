using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Users.Database.Entity;

namespace Users.Database.Context
{
    /// <summary>
    /// Database context of Users. Inherits from IdentityDbContext, which provides all the Identity tables (users, roles, user roles, etc.).
    /// </summary>
    public class UsersDbContext : IdentityDbContext<UserAccount>
    {
        public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
        {
        }
    }
}
