using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Agencias_de_tour.Migrations
{
    /// <inheritdoc />
    public partial class Addpaisdestino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Paises",
                columns: new[] { "PaisId", "Nombre" },
                values: new object[,]
                {
                    { 3, "Alemania" },
                    { 4, "Francia" },
                    { 5, "Lituania" },
                    { 6, "Peru" },
                    { 7, "Letonia" },
                    { 8, "Colombia" }
                });

            migrationBuilder.InsertData(
                table: "Destinos",
                columns: new[] { "DestinoId", "DuracionDias", "DuracionHoras", "Nombre", "PaisId" },
                values: new object[,]
                {
                    { 3, 7, 8, "Berlín", 3 },
                    { 4, 13, 8, "Paris", 4 },
                    { 5, 8, 8, "Vilna", 5 },
                    { 6, 5, 5, "Lima", 6 },
                    { 7, 30, 8, "Riga", 7 },
                    { 8, 17, 8, "Medellín", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "DestinoId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Paises",
                keyColumn: "PaisId",
                keyValue: 8);
        }
    }
}
