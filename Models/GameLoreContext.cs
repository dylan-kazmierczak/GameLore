using System;
using Microsoft.EntityFrameworkCore;

namespace GameLore.Models
{
    public class GameLoreContext : DbContext
    {
        public GameLoreContext(DbContextOptions<GameLoreContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EditHistory> EditHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Platformer" },
                new Category { Id = 2, Name = "Console" },
                new Category { Id = 3, Name = "Arcade" }
            );

            // Seed articles with static Created date to avoid pending model changes
            modelBuilder.Entity<Article>().HasData(
                new Article
                {
                    Id = 1,
                    Title = "Super Mario Bros.",
                    CategoryId = 1,
                    Content = "A revolutionary platformer that defined the 8-bit era.",
                    Updated = new DateTime(2025, 10, 30),
                    Created = new DateTime(2025, 11, 25, 14, 17, 11, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 2,
                    Title = "The Legend of Zelda",
                    CategoryId = 1,
                    Content = "An influential action-adventure that introduced open exploration.",
                    Updated = new DateTime(2025, 9, 15),
                    Created = new DateTime(2025, 9, 15, 10, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 3,
                    Title = "Sonic the Hedgehog",
                    CategoryId = 1,
                    Content = "SEGA's speed-focused platformer that became an instant mascot hit.",
                    Updated = new DateTime(2025, 8, 20),
                    Created = new DateTime(2025, 8, 20, 11, 30, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 4,
                    Title = "Pac-Man",
                    CategoryId = 3,
                    Content = "A defining arcade game that popularized maze-chase gameplay.",
                    Updated = new DateTime(2025, 7, 5),
                    Created = new DateTime(2025, 7, 5, 9, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 5,
                    Title = "Tetris",
                    CategoryId = 3,
                    Content = "A timeless puzzle game known for its elegant mechanics and music.",
                    Updated = new DateTime(2025, 6, 1),
                    Created = new DateTime(2025, 6, 1, 12, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 6,
                    Title = "Halo: Combat Evolved",
                    CategoryId = 2,
                    Content = "A landmark console FPS that helped define Xbox as a platform.",
                    Updated = new DateTime(2025, 5, 10),
                    Created = new DateTime(2025, 5, 10, 14, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 7,
                    Title = "Street Fighter II",
                    CategoryId = 3,
                    Content = "A cornerstone fighting game that popularized competitive arcade play.",
                    Updated = new DateTime(2025, 4, 22),
                    Created = new DateTime(2025, 4, 22, 16, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 8,
                    Title = "Metroid",
                    CategoryId = 1,
                    Content = "An atmospheric action-platformer that introduced exploration and tech upgrades.",
                    Updated = new DateTime(2025, 3, 18),
                    Created = new DateTime(2025, 3, 18, 10, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 9,
                    Title = "Donkey Kong",
                    CategoryId = 3,
                    Content = "An early arcade platformer that introduced Mario to the world.",
                    Updated = new DateTime(2025, 2, 14),
                    Created = new DateTime(2025, 2, 14, 9, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 10,
                    Title = "Final Fantasy VII",
                    CategoryId = 2,
                    Content = "A landmark RPG that popularized the genre on consoles worldwide.",
                    Updated = new DateTime(2025, 1, 30),
                    Created = new DateTime(2025, 1, 30, 13, 0, 0, DateTimeKind.Utc),
                    Author = "Admin"
                },
                new Article
                {
                    Id = 11,
                    Title = "Chrono Trigger",
                    CategoryId = 2,
                    Content = "A beloved RPG known for its time-travel story and multiple endings.",
                    Updated = new DateTime(2025, 1, 5),
                    Created = new DateTime(2025, 1, 5, 8, 30, 0, DateTimeKind.Utc),
                    Author = "Admin"
                }
            );

            // Seed edit history
            modelBuilder.Entity<EditHistory>().HasData(
                new EditHistory { Id = 1, ArticleId = 1, Date = new DateTime(2025, 10, 28), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 2, ArticleId = 1, Date = new DateTime(2025, 10, 30), Editor = "Editor01", Note = "Updated gameplay description" },
                new EditHistory { Id = 3, ArticleId = 2, Date = new DateTime(2025, 9, 15), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 4, ArticleId = 3, Date = new DateTime(2025, 8, 20), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 5, ArticleId = 4, Date = new DateTime(2025, 7, 5), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 6, ArticleId = 5, Date = new DateTime(2025, 6, 1), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 7, ArticleId = 6, Date = new DateTime(2025, 5, 10), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 8, ArticleId = 7, Date = new DateTime(2025, 4, 22), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 9, ArticleId = 8, Date = new DateTime(2025, 3, 18), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 10, ArticleId = 9, Date = new DateTime(2025, 2, 14), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 11, ArticleId = 10, Date = new DateTime(2025, 1, 30), Editor = "Admin", Note = "Initial creation" },
                new EditHistory { Id = 12, ArticleId = 11, Date = new DateTime(2025, 1, 5), Editor = "Admin", Note = "Initial creation" }
            );
        }
    }
}
