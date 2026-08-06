using LibraryApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace LibraryApp.Data
{
    //public class AppDbContext : DbContext
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Models.Book> Books { get; set; }
        public DbSet<Models.Author> Authors { get; set; }
        public DbSet<Models.Customer> Customers { get; set; }
        public DbSet<Models.LibraryBranch> LibraryBranches { get; set; }
        public DbSet<Models.Requisition> Requisitions { get; set; }

        private readonly IConfiguration _configuration;

        /*
        public AppDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        */

        // Change: Constructor must accept DbContextOptions for API DI to work
        public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // FIX: Only configure SQLite if the options haven't already been configured
            // (e.g., by the Unit Tests using InMemory database)
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(_configuration.GetConnectionString("DefaultConnection"));
            }
        }
        /*
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_configuration.GetConnectionString("DefaultConnection"));
        }
        */
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Define relationship between Identity user and Customer
            builder.Entity<ApplicationUser>()
                   .HasOne(u => u.Customer)
                   .WithOne()
                   .HasForeignKey<ApplicationUser>(u => u.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }

}
