using Microsoft.EntityFrameworkCore;
using Patients.Database.Entity;

namespace Patients.Database.Seed
{
    public class PatientsSeedData
    {

        /// <summary>
        /// Adds 20 demonstration patients with HasData. They are inserted by the SeedPatients migration.
        /// IMPORTANT! Demonstration data only: to remove in production, with a new migration.
        /// </summary>
        /// <param name="modelBuilder">The model builder of the DatabaseContext.</param>
        public static void CreateSeedPatients(ModelBuilder modelBuilder)
        {

            //// TABLE PATIENTS
            modelBuilder.Entity<Patient>()
                .HasData(
                    new() { Id = 1, FirstName = "Camille", LastName = "Laurent", Birthday = new DateOnly(1992, 4, 15), Gender = Genders.Female, Address = "12 Rue des Lilas, 75011 Paris", PhoneNumber = "+33 6 12 34 56 78" },
                    new() { Id = 2, FirstName = "Lucas", LastName = "Moreau", Birthday = new DateOnly(1985, 11, 3), Gender = Genders.Male, Address = "48 Avenue Victor Hugo, 69003 Lyon", PhoneNumber = "+33 6 23 45 67 89" },
                    new() { Id = 3, FirstName = "Inès", LastName = "Benali", Birthday = new DateOnly(2001, 7, 22), Gender = Genders.Female, Address = "5 Impasse du Moulin, 31000 Toulouse", PhoneNumber = "+33 7 34 56 78 90" },
                    new() { Id = 4, FirstName = "Thomas", LastName = "Bernard", Birthday = new DateOnly(1954, 2, 9), Gender = Genders.Male, Address = "91 Boulevard de la Mer, 06000 Nice", PhoneNumber = "+33 4 93 11 22 33" },
                    new() { Id = 5, FirstName = "Chloé", LastName = "Rousseau", Birthday = new DateOnly(2018, 9, 30), Gender = Genders.Female, Address = "24 Rue Gambetta, 33000 Bordeaux", PhoneNumber = null },
                    new() { Id = 6, FirstName = "Nathan", LastName = "Petit", Birthday = new DateOnly(1997, 1, 18), Gender = Genders.Male, Address = null, PhoneNumber = "+33 6 45 67 89 01" },
                    new() { Id = 7, FirstName = "Sofia", LastName = "Martinez", Birthday = new DateOnly(1978, 6, 12), Gender = Genders.Female, Address = "17 Rue du Port, 44000 Nantes", PhoneNumber = "+33 6 56 78 90 12" },
                    new() { Id = 8, FirstName = "Hugo", LastName = "Lefèvre", Birthday = new DateOnly(2023, 12, 5), Gender = Genders.Male, Address = "8 Allée des Cerisiers, 67000 Strasbourg", PhoneNumber = null },
                    new() { Id = 9, FirstName = "Élodie", LastName = "Simon", Birthday = new DateOnly(1966, 8, 27), Gender = Genders.Female, Address = "63 Rue Nationale, 59000 Lille", PhoneNumber = "+33 3 20 44 55 66" },
                    new() { Id = 10, FirstName = "Arthur", LastName = "Michel", Birthday = new DateOnly(1990, 3, 14), Gender = Genders.Male, Address = "102 Rue de la République, 13001 Marseille", PhoneNumber = "+33 7 67 89 01 23" },
                    new() { Id = 11, FirstName = "Manon", LastName = "Garcia", Birthday = new DateOnly(2005, 10, 8), Gender = Genders.Female, Address = null, PhoneNumber = null },
                    new() { Id = 12, FirstName = "Maxime", LastName = "David", Birthday = new DateOnly(1948, 5, 21), Gender = Genders.Male, Address = "3 Place Bellecour, 69002 Lyon", PhoneNumber = "+33 6 78 90 12 34" },
                    new() { Id = 13, FirstName = "Léa", LastName = "Bertrand", Birthday = new DateOnly(1995, 12, 19), Gender = Genders.Female, Address = "76 Rue Sainte-Catherine, 33000 Bordeaux", PhoneNumber = "+33 6 89 01 23 45" },
                    new() { Id = 14, FirstName = "Gabriel", LastName = "Robert", Birthday = new DateOnly(1981, 7, 2), Gender = Genders.Male, Address = "19 Chemin des Vignes, 21000 Dijon", PhoneNumber = "+33 6 90 12 34 56" },
                    new() { Id = 15, FirstName = "Amélie", LastName = "Richard", Birthday = new DateOnly(2012, 3, 25), Gender = Genders.Female, Address = "41 Rue de la Gare, 35000 Rennes", PhoneNumber = "+33 2 99 77 88 99" },
                    new() { Id = 16, FirstName = "Enzo", LastName = "Durand", Birthday = new DateOnly(1999, 9, 11), Gender = Genders.Male, Address = "55 Rue Voltaire, 34000 Montpellier", PhoneNumber = "+33 7 11 22 33 44" },
                    new() { Id = 17, FirstName = "Claire", LastName = "Dubois", Birthday = new DateOnly(1960, 1, 29), Gender = Genders.Female, Address = "14 Boulevard Jean Jaurès, 37000 Tours", PhoneNumber = "+33 6 22 33 44 55" },
                    new() { Id = 18, FirstName = "Noah", LastName = "Lambert", Birthday = new DateOnly(2008, 6, 16), Gender = Genders.Male, Address = "29 Rue de l'Horloge, 76000 Rouen", PhoneNumber = "+33 6 33 44 55 66" },
                    new() { Id = 19, FirstName = "Sarah", LastName = "Fontaine", Birthday = new DateOnly(1988, 10, 4), Gender = Genders.Female, Address = "84 Avenue de la Paix, 57000 Metz", PhoneNumber = "+33 6 44 55 66 77" },
                    new() { Id = 20, FirstName = "Louis", LastName = "Chevalier", Birthday = new DateOnly(1973, 4, 26), Gender = Genders.Male, Address = "11 Rue des Martyrs, 75009 Paris", PhoneNumber = "+33 6 55 66 77 88" });
        }
    }
}
