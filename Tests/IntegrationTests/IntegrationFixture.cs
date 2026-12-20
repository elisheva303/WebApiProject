using Tests.Shared;

namespace IntegrationTests
{
    public sealed class IntegrationFixture : IAsyncLifetime
    {
        public TestDatabase Database { get; } = new();
        public TestWebApp App { get; }

        public IntegrationFixture()
        {
            App = new TestWebApp(Database.ConnectionString);
        }

        public async Task InitializeAsync()
        {
            App.EnsureUsesTestDatabase();
            await Database.CreateAsync();
        }

        public async Task DisposeAsync()
        {
            await App.DisposeAsync();
            await Database.DeleteAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class IntegrationCollection : ICollectionFixture<IntegrationFixture>
    {
        public const string Name = "Integration";
    }
}
