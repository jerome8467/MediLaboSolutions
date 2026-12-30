using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Patients.Database.Migrations
{
    /// <inheritdoc />
    public partial class SplitAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Patients",
                newName: "Street");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Patients",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Paris", "75011", "12 Rue des Lilas" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Lyon", "69003", "48 Avenue Victor Hugo" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Toulouse", "31000", "5 Impasse du Moulin" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Nice", "06000", "91 Boulevard de la Mer" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Bordeaux", "33000", "24 Rue Gambetta" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "City", "PostalCode" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Nantes", "44000", "17 Rue du Port" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Strasbourg", "67000", "8 Allée des Cerisiers" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Lille", "59000", "63 Rue Nationale" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Marseille", "13001", "102 Rue de la République" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "City", "PostalCode" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Lyon", "69002", "3 Place Bellecour" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Bordeaux", "33000", "76 Rue Sainte-Catherine" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Dijon", "21000", "19 Chemin des Vignes" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Rennes", "35000", "41 Rue de la Gare" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Montpellier", "34000", "55 Rue Voltaire" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Tours", "37000", "14 Boulevard Jean Jaurès" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Rouen", "76000", "29 Rue de l'Horloge" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Metz", "57000", "84 Avenue de la Paix" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "City", "PostalCode", "Street" },
                values: new object[] { "Paris", "75009", "11 Rue des Martyrs" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Patients");

            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Patients",
                newName: "Address");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1,
                column: "Address",
                value: "12 Rue des Lilas, 75011 Paris");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2,
                column: "Address",
                value: "48 Avenue Victor Hugo, 69003 Lyon");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3,
                column: "Address",
                value: "5 Impasse du Moulin, 31000 Toulouse");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4,
                column: "Address",
                value: "91 Boulevard de la Mer, 06000 Nice");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5,
                column: "Address",
                value: "24 Rue Gambetta, 33000 Bordeaux");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 7,
                column: "Address",
                value: "17 Rue du Port, 44000 Nantes");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 8,
                column: "Address",
                value: "8 Allée des Cerisiers, 67000 Strasbourg");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 9,
                column: "Address",
                value: "63 Rue Nationale, 59000 Lille");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 10,
                column: "Address",
                value: "102 Rue de la République, 13001 Marseille");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 12,
                column: "Address",
                value: "3 Place Bellecour, 69002 Lyon");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 13,
                column: "Address",
                value: "76 Rue Sainte-Catherine, 33000 Bordeaux");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 14,
                column: "Address",
                value: "19 Chemin des Vignes, 21000 Dijon");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 15,
                column: "Address",
                value: "41 Rue de la Gare, 35000 Rennes");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 16,
                column: "Address",
                value: "55 Rue Voltaire, 34000 Montpellier");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 17,
                column: "Address",
                value: "14 Boulevard Jean Jaurès, 37000 Tours");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 18,
                column: "Address",
                value: "29 Rue de l'Horloge, 76000 Rouen");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 19,
                column: "Address",
                value: "84 Avenue de la Paix, 57000 Metz");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 20,
                column: "Address",
                value: "11 Rue des Martyrs, 75009 Paris");
        }
    }
}
