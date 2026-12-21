using Microsoft.Playwright;
using Tests.Shared;

namespace E2ETests
{
    /// <summary>
    /// Runs the real site on a free local port and opens an installed browser.
    /// Set E2E_BROWSER to "chrome" to use Chrome instead of Edge.
    /// </summary>
    public sealed class E2EFixture : IAsyncLifetime
    {
        private readonly TestWebApp app;
        private IPlaywright? playwright;
        private IBrowser? browser;

        public TestDatabase Database { get; } = new();
        public string BaseUrl { get; private set; } = "";
        public IBrowser Browser => browser ?? throw new InvalidOperationException("The browser did not start.");

        public E2EFixture()
        {
            app = new TestWebApp(Database.ConnectionString);
        }

        public async Task InitializeAsync()
        {
            app.UseKestrel(0);
            app.StartServer();
            app.EnsureUsesTestDatabase();
            BaseUrl = app.ClientOptions.BaseAddress.ToString();
            await Database.CreateAsync();

            playwright = await Playwright.CreateAsync();
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Channel = Environment.GetEnvironmentVariable("E2E_BROWSER") ?? "msedge"
            });
        }

        public async Task DisposeAsync()
        {
            if (browser != null)
                await browser.DisposeAsync();
            playwright?.Dispose();
            await app.DisposeAsync();
            await Database.DeleteAsync();
        }
    }

    /// <summary>All browser tests share one server, one database and one browser.</summary>
    [CollectionDefinition(Name)]
    public class E2ECollection : ICollectionFixture<E2EFixture>
    {
        public const string Name = "E2E";
    }
}
