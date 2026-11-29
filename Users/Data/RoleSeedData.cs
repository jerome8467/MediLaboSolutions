using Microsoft.AspNetCore.Identity;

namespace Users.Data
{
    public class RoleSeedData
    {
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
