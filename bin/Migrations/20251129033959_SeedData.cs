using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Agencias_de_tour.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Paises",
                columns: new[] { "PaisId", "Nombre" },
                values: new object[,]
                {
                    { 1, "República Dominicana" },
                    { 2, "México" }
                });

            migrationBuilder.InsertData(
                table: "Destinos",
                columns: new[] { "DestinoId", "DuracionDias", "DuracionHoras", "Nombre", "PaisId" },
                values: new object[,]
                {
                    { 1, 3, 5, "Punta Cana", 1 },
                    { 2, 4, 10, "Cancún", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 2);
        }
    }
}
