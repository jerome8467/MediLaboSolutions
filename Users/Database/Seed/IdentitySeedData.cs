using Microsoft.AspNetCore.Identity;
using Users.Database.Entity;

namespace Users.Database.Seed
{
    public class IdentitySeedData
    {

        /// <summary>
        /// Creates the two demonstration accounts (one Organisateur, one Praticien) if the database has no user yet.
        /// The passwords come from the "SeedPasswords" section of appsettings.Development.json.
        /// IMPORTANT! Demonstration data only: to remove or disable in production.
        /// </summary>
        /// <param name="userManager">The Identity manager used to create the accounts and assign their roles.</param>
        /// <param name="configuration">The configuration that contains the demonstration passwords.</param>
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