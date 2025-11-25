using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameLore.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Editor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EditHistories_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Platformer" },
                    { 2, "Console" },
                    { 3, "Arcade" }
                });

            migrationBuilder.InsertData(
                table: "Articles",
                columns: new[] { "Id", "Author", "CategoryId", "Content", "Created", "Title", "Updated" },
                values: new object[,]
                {
                    { 1, "Admin", 1, "A revolutionary platformer that defined the 8-bit era.", new DateTime(2025, 11, 25, 14, 17, 11, 0, DateTimeKind.Utc), "Super Mario Bros.", new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Admin", 1, "An influential action-adventure that introduced open exploration.", new DateTime(2025, 9, 15, 10, 0, 0, 0, DateTimeKind.Utc), "The Legend of Zelda", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Admin", 1, "SEGA's speed-focused platformer that became an instant mascot hit.", new DateTime(2025, 8, 20, 11, 30, 0, 0, DateTimeKind.Utc), "Sonic the Hedgehog", new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Admin", 3, "A defining arcade game that popularized maze-chase gameplay.", new DateTime(2025, 7, 5, 9, 0, 0, 0, DateTimeKind.Utc), "Pac-Man", new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Admin", 3, "A timeless puzzle game known for its elegant mechanics and music.", new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Tetris", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Admin", 2, "A landmark console FPS that helped define Xbox as a platform.", new DateTime(2025, 5, 10, 14, 0, 0, 0, DateTimeKind.Utc), "Halo: Combat Evolved", new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Admin", 3, "A cornerstone fighting game that popularized competitive arcade play.", new DateTime(2025, 4, 22, 16, 0, 0, 0, DateTimeKind.Utc), "Street Fighter II", new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Admin", 1, "An atmospheric action-platformer that introduced exploration and tech upgrades.", new DateTime(2025, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Metroid", new DateTime(2025, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Admin", 3, "An early arcade platformer that introduced Mario to the world.", new DateTime(2025, 2, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Donkey Kong", new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Admin", 2, "A landmark RPG that popularized the genre on consoles worldwide.", new DateTime(2025, 1, 30, 13, 0, 0, 0, DateTimeKind.Utc), "Final Fantasy VII", new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Admin", 2, "A beloved RPG known for its time-travel story and multiple endings.", new DateTime(2025, 1, 5, 8, 30, 0, 0, DateTimeKind.Utc), "Chrono Trigger", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "EditHistories",
                columns: new[] { "Id", "ArticleId", "Date", "Editor", "Note" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 2, 1, new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Editor01", "Updated gameplay description" },
                    { 3, 2, new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 4, 3, new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 5, 4, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 6, 5, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 7, 6, new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 8, 7, new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 9, 8, new DateTime(2025, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 10, 9, new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 11, 10, new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" },
                    { 12, 11, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", "Initial creation" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_CategoryId",
                table: "Articles",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_EditHistories_ArticleId",
                table: "EditHistories",
                column: "ArticleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EditHistories");

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
