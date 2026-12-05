using Microsoft.AspNetCore.Identity;
using Users.Database.Entity;

namespace Users.Database.Seed
{
    public class IdentitySeedData
    {


        public static async Task SeedUsers(UserManager<UserAccount> userManager, IConfiguration configuration)
        {
            if (!userManager.Users.Any())
            {
                UserAccount claireMorel = new UserAccount
                {
                    UserName = "Claire.Morel1984",
                    FirstName = "Claire",
                    LastName = "Morel"
                };
                await userManager.CreateAsync(claireMorel, configuration["SeedPasswords:ClaireMorel"]!);
                await userManager.AddToRoleAsync(claireMorel, "Organisateur");

                UserAccount julienGarnier = new UserAccount
                {
                    UserName = "Julien.Garnier1979",
                    FirstName = "Julien",
                    LastName = "Garnier"
                };
                await userManager.CreateAsync(julienGarnier, configuration["SeedPasswords:JulienGarnier"]!);
                await userManager.AddToRoleAsync(julienGarnier, "Praticien");
            }
        }
    }
}