using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Models;

namespace Tests.Shared
{
    /// <summary>The real application, configured to use the temporary test database.</summary>
    public sealed class TestWebApp : WebApplicationFactory<Program>
    {
        private readonly string connectionString;

        public TestWebApp(string connectionString)
        {
            this.connectionString = connectionString;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:ShopConnection", connectionString);
        }

        public void EnsureUsesTestDatabase()
        {
            using var scope = Services.CreateScope();
            TestDatabase.EnsureIsTestDatabase(scope.ServiceProvider.GetRequiredService<shopContext>());
        }
    }
}
