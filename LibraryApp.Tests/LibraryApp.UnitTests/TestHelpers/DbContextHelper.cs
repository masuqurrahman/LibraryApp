using LibraryApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Required for IConfiguration
using System;
using System.Collections.Generic;

namespace LibraryApp.UnitTests.TestHelpers
{
    public static class DbContextHelper
    {
        public static AppDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                // Important: Ignore the "Include" warnings for In-Memory tests
                .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            // Create a dummy configuration to satisfy the constructor
            var myConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {"ConnectionStrings:DefaultConnection", "ignored"}
                })
                .Build();

            return new AppDbContext(options, myConfiguration);
        }
    }
}