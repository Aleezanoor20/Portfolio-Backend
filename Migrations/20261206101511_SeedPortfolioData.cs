using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class SeedPortfolioData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Blogposts",
                columns: new[] { "Id", "Inhoud", "Publicatiedatum", "Titel" },
                values: new object[,]
                {
                    { 1, "My experience learning programming and developing my skills as an HBO-ICT student. During my studies, I have worked with Java, object-oriented programming and web development.", new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "My Coding Journey" },
                    { 2, "Drawing is one of my hobbies and gives me a way to express my creativity outside of programming.", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drawing & Creativity" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Beschrijving", "Categorie", "Datum", "GitHubUrl", "Titel" },
                values: new object[,]
                {
                    { 1, "A portfolio website created during my HBO-ICT studies.", "Web Development", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://github.com/", "Portfolio Website" },
                    { 2, "A project for managing activities, locations and event sessions.", "Software Development", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://github.com/", "Campus EventDesk" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Blogposts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Blogposts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
