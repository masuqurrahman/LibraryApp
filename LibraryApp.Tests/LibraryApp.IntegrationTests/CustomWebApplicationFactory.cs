using LibraryApp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using System.Linq;
using System;

namespace LibraryApp.IntegrationTests
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        // ========================================================================
        // 🛠️ CONFIGURATION SWITCH
        // Set to 'true' for fast In-Memory tests.
        // Set to 'false' for real SQLite file tests (validates Foreign Keys, etc).
        // ========================================================================
        private static readonly bool UseInMemory = false;

        private const string TestDbFileName = "integration_tests.db";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // 1. Set Environment to "Testing" to skip Program.cs DB registration
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // 2. "Scorched Earth" Removal of ANY existing DB services
                // This ensures we start with a clean slate regardless of what Program.cs did.
                var dbServices = services.Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType == typeof(AppDbContext) ||
                    d.ServiceType == typeof(DbConnection)
                ).ToList();

                foreach (var service in dbServices)
                {
                    services.Remove(service);
                }

                // 3. Register the Database Provider based on the Switch
                if (UseInMemory)
                {
                    // Option A: In-Memory (Fast, but ignores constraints)
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("IntegrationTestDb");
                        options.EnableSensitiveDataLogging();
                    });
                }
                else
                {
                    // Option B: Real SQLite (Slower, but enforces constraints)
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseSqlite($"Data Source={TestDbFileName}");
                    });
                }

                // 4. Common Seeding Logic (Runs for BOTH modes)
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<AppDbContext>();

                    // Reset Database state
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();

                    // Seed Data if empty
                    if (!db.Books.Any())
                    {
                        // Create Dependencies
                        var author = new LibraryApp.Models.Author
                        {
                            Id = 1,
                            Name = "Integration Author",
                            DateOfBirth = DateTime.Now,
                            Nationality = LibraryApp.Models.Author.AuthorNationality.Canadian
                        };
                        db.Authors.Add(author);

                        var branch = new LibraryApp.Models.LibraryBranch
                        {
                            Id = 1,
                            BranchName = "Integration Branch",
                            Location = LibraryApp.Models.LibraryBranch.BCLibraryLocation.VancouverCentral
                        };
                        db.LibraryBranches.Add(branch);

                        // Create Book
                        db.Books.Add(new LibraryApp.Models.Book
                        {
                            Id = 1,
                            Title = "Integration Book",
                            AuthorId = 1,
                            LibraryBranchId = 1,
                            Price = 10,
                            Category = LibraryApp.Models.Book.BookCategory.Fiction
                        });

                        db.SaveChanges();
                    }
                }
            });
        }
    }
}