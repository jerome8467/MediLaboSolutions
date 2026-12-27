using Microsoft.AspNetCore.Identity;

namespace Users.Database.Seed
{
    public class RoleSeedData
    {
        /// <summary>
        /// Creates the two roles of the application (Organisateur and Praticien) if they do not exist yet.
        /// </summary>
        /// <param name="roleManager">The Identity manager used to check and create the roles.</param>
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if(!await roleManager.RoleExistsAsync("Organisateur"))
            {
                await roleManager.CreateAsync(new IdentityRole("Organisateur"));
            }

            if(!await roleManager.RoleExistsAsync("Praticien"))
            {
                await roleManager.CreateAsync(new IdentityRole("Praticien"));
            }
        }
    }
}
