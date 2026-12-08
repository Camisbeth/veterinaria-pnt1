using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Veterinaria.Data.Migrations
{
    /// <inheritdoc />
    public partial class Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "Apellido", "Discriminator", "Dni", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, "Gómez", "Dueno", "30111222", "Laura", "1155550001" },
                    { 2, "Pérez", "Dueno", "28333444", "Martín", null }
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "Apellido", "Discriminator", "Dni", "Especialidad", "Matricula", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 3, "Crippa", "Veterinario", "40333555", "Gatos", "MK90013", "Santiago", null },
                    { 4, "Coré", "Veterinario", "38999000", "Perros", "MK13242", "Camila", null }
                });

            migrationBuilder.InsertData(
                table: "Mascotas",
                columns: new[] { "Id", "DuenoId", "Especie", "FechaNacimiento", "Nombre" },
                values: new object[,]
                {
                    { 1, 1, "Gato", new DateTime(2020, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bruce Wayne" },
                    { 2, 2, "Perro", new DateTime(2020, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sansa" },
                    { 3, 1, "Gato", new DateTime(2025, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Antonia" }
                });

            migrationBuilder.InsertData(
                table: "Turnos",
                columns: new[] { "Id", "FechaHora", "MascotaId", "Motivo", "VeterinarioId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, "Consulta", 3 },
                    { 2, new DateTime(2026, 6, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, "Vacunación", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mascotas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Turnos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Turnos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Mascotas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Mascotas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
