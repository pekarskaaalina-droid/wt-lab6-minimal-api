using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wt6MinimalApi_pekarskaya.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "AverageGrade", "Email", "FullName", "Group", "IsActive" },
                values: new object[,]
                {
                    { 1, 8.75, "ivanov@example.com", "Иванов Иван Иванович", "УИР-2", true },
                    { 2, 9.1999999999999993, "petrova@example.com", "Петрова Анна Сергеевна", "УИР-3", true },
                    { 3, 7.5, "sidorov@example.com", "Сидоров Олег Дмитриевич", "УИР-2", false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
