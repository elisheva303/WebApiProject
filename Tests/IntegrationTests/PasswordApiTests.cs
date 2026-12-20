using System.Net.Http.Json;

namespace IntegrationTests
{
    /// <summary>HTTP requests to /api/Password through the real application.</summary>
    [Collection(IntegrationCollection.Name)]
    public class PasswordApiTests
    {
        private readonly HttpClient client;

        public PasswordApiTests(IntegrationFixture fixture)
        {
            client = fixture.App.CreateClient();
        }

        [Fact]
        public async Task Post_ReturnsTheScore()
        {
            var response = await client.PostAsJsonAsync("/api/Password", "xK9#mQ2$vL7!pR4z");

            Assert.Equal(4, await response.Content.ReadFromJsonAsync<int>());
        }
    }
}
