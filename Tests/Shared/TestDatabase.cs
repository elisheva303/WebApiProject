using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Tests.Shared
{
    /// <summary>
    /// A temporary SQL Server database that exists only for one test run.
    /// Set TEST_SQL_SERVER to use a server other than LocalDB.
    /// </summary>
    public sealed class TestDatabase
    {
        private const string NamePrefix = "WebApiTests_";

        public string Name { get; } = NamePrefix + Guid.NewGuid().ToString("N");
        public string ConnectionString { get; }

        public TestDatabase()
        {
            var server = Environment.GetEnvironmentVariable("TEST_SQL_SERVER") ?? @"(localdb)\MSSQLLocalDB";
            ConnectionString =
                $"Data Source={server};Initial Catalog={Name};Integrated Security=True;Trust Server Certificate=True;Connect Timeout=60";
        }

        public shopContext CreateContext()
        {
            return new shopContext(new DbContextOptionsBuilder<shopContext>().UseSqlServer(ConnectionString).Options);
        }

        public async Task CreateAsync()
        {
            await using var context = CreateContext();
            await context.Database.EnsureCreatedAsync();
        }

        public async Task DeleteAsync()
        {
            await using var context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }

        /// <summary>Stops the run if a context points at any database other than a temporary one.</summary>
        public static void EnsureIsTestDatabase(shopContext context)
        {
            var database = context.Database.GetDbConnection().Database;
            if (!database.StartsWith(NamePrefix, StringComparison.Ordinal))
                throw new InvalidOperationException($"Tests must not use the database '{database}'.");
        }
    }
}
