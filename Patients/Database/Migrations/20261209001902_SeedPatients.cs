using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Patients.Database.Migrations
{
    /// <inheritdoc />
    public partial class SeedPatients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "Birthday", "FirstName", "Gender", "LastName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "12 Rue des Lilas, 75011 Paris", new DateOnly(1992, 4, 15), "Camille", 0, "Laurent", "+33 6 12 34 56 78" },
                    { 2, "48 Avenue Victor Hugo, 69003 Lyon", new DateOnly(1985, 11, 3), "Lucas", 1, "Moreau", "+33 6 23 45 67 89" },
                    { 3, "5 Impasse du Moulin, 31000 Toulouse", new DateOnly(2001, 7, 22), "Inès", 0, "Benali", "+33 7 34 56 78 90" },
                    { 4, "91 Boulevard de la Mer, 06000 Nice", new DateOnly(1954, 2, 9), "Thomas", 1, "Bernard", "+33 4 93 11 22 33" },
                    { 5, "24 Rue Gambetta, 33000 Bordeaux", new DateOnly(2018, 9, 30), "Chloé", 0, "Rousseau", null },
                    { 6, null, new DateOnly(1997, 1, 18), "Nathan", 1, "Petit", "+33 6 45 67 89 01" },
                    { 7, "17 Rue du Port, 44000 Nantes", new DateOnly(1978, 6, 12), "Sofia", 0, "Martinez", "+33 6 56 78 90 12" },
                    { 8, "8 Allée des Cerisiers, 67000 Strasbourg", new DateOnly(2023, 12, 5), "Hugo", 1, "Lefèvre", null },
                    { 9, "63 Rue Nationale, 59000 Lille", new DateOnly(1966, 8, 27), "Élodie", 0, "Simon", "+33 3 20 44 55 66" },
                    { 10, "102 Rue de la République, 13001 Marseille", new DateOnly(1990, 3, 14), "Arthur", 1, "Michel", "+33 7 67 89 01 23" },
                    { 11, null, new DateOnly(2005, 10, 8), "Manon", 0, "Garcia", null },
                    { 12, "3 Place Bellecour, 69002 Lyon", new DateOnly(1948, 5, 21), "Maxime", 1, "David", "+33 6 78 90 12 34" },
                    { 13, "76 Rue Sainte-Catherine, 33000 Bordeaux", new DateOnly(1995, 12, 19), "Léa", 0, "Bertrand", "+33 6 89 01 23 45" },
                    { 14, "19 Chemin des Vignes, 21000 Dijon", new DateOnly(1981, 7, 2), "Gabriel", 1, "Robert", "+33 6 90 12 34 56" },
                    { 15, "41 Rue de la Gare, 35000 Rennes", new DateOnly(2012, 3, 25), "Amélie", 0, "Richard", "+33 2 99 77 88 99" },
                    { 16, "55 Rue Voltaire, 34000 Montpellier", new DateOnly(1999, 9, 11), "Enzo", 1, "Durand", "+33 7 11 22 33 44" },
                    { 17, "14 Boulevard Jean Jaurès, 37000 Tours", new DateOnly(1960, 1, 29), "Claire", 0, "Dubois", "+33 6 22 33 44 55" },
                    { 18, "29 Rue de l'Horloge, 76000 Rouen", new DateOnly(2008, 6, 16), "Noah", 1, "Lambert", "+33 6 33 44 55 66" },
                    { 19, "84 Avenue de la Paix, 57000 Metz", new DateOnly(1988, 10, 4), "Sarah", 0, "Fontaine", "+33 6 44 55 66 77" },
                    { 20, "11 Rue des Martyrs, 75009 Paris", new DateOnly(1973, 4, 26), "Louis", 1, "Chevalier", "+33 6 55 66 77 88" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
