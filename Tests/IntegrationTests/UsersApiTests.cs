using System.Net;
using System.Net.Http.Json;
using System.Text;
using DTOs;

namespace IntegrationTests
{
    /// <summary>HTTP requests to /api/Users through every real layer, down to SQL Server.</summary>
    [Collection(IntegrationCollection.Name)]
    public class UsersApiTests
    {
        private const string Password = "Secret-Pw-1";

        private readonly HttpClient client;

        public UsersApiTests(IntegrationFixture fixture)
        {
            client = fixture.App.CreateClient();
        }

        private static UserDtoPost NewUser() => new($"{Guid.NewGuid():N}@test.com", Password, "Dana", "Levi");

        private Task<HttpResponseMessage> Login(string? email, string? password) =>
            client.PostAsJsonAsync("/api/Users/Login", new { email, password });

        private async Task<UserDtoGet> Register(UserDtoPost user)
        {
            var response = await client.PostAsJsonAsync("/api/Users", user);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<UserDtoGet>())!;
        }

        // The columns have a fixed length, so names come back from the database padded with spaces.
        private static async Task<UserDtoGet> ReadUser(HttpResponseMessage response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var user = (await response.Content.ReadFromJsonAsync<UserDtoGet>())!;
            return user with { FirstName = user.FirstName.TrimEnd(), LastName = user.LastName.TrimEnd() };
        }

        private async Task AssertPostAndPutReturn(HttpStatusCode expected, string field, string? value)
        {
            var user = await Register(NewUser());
            var body = new Dictionary<string, string?>
            {
                ["email"] = $"{Guid.NewGuid():N}@test.com",
                ["password"] = Password,
                ["firstName"] = "Noa",
                ["lastName"] = "Cohen"
            };
            body[field] = value;

            Assert.Equal(expected, (await client.PostAsJsonAsync("/api/Users", body)).StatusCode);
            Assert.Equal(expected, (await client.PutAsJsonAsync($"/api/Users/{user.Id}", body)).StatusCode);
            Assert.Equal(user, await ReadUser(await client.GetAsync($"/api/Users/{user.Id}")));
        }

        [Fact]
        public async Task FullUserLifecycle_Works()
        {
            var input = NewUser();
            var created = await client.PostAsJsonAsync("/api/Users", input);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var id = (await created.Content.ReadFromJsonAsync<UserDtoGet>())!.Id;

            Assert.Equal(new UserDtoGet(id, "Dana", "Levi"), await ReadUser(await client.GetAsync(created.Headers.Location)));
            Assert.Equal(new UserDtoGet(id, "Dana", "Levi"), await ReadUser(await Login(input.Email, Password)));

            var changed = input with { Password = "New-Pw-2", FirstName = "Noa" };
            Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/Users/{id}", changed)).StatusCode);

            Assert.Equal(HttpStatusCode.NotFound, (await Login(input.Email, Password)).StatusCode);
            Assert.Equal(new UserDtoGet(id, "Noa", "Levi"), await ReadUser(await Login(input.Email, "New-Pw-2")));
        }

        [Fact]
        public async Task Responses_NeverContainThePassword()
        {
            var input = NewUser();
            var created = await client.PostAsJsonAsync("/api/Users", input);
            var responses = new[]
            {
                created,
                await client.GetAsync(created.Headers.Location),
                await Login(input.Email, Password)
            };

            foreach (var response in responses)
            {
                var body = await response.Content.ReadAsStringAsync();
                Assert.True(response.IsSuccessStatusCode, body);
                Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(Password, body);
            }
        }

        [Theory]
        [InlineData("2147483647", HttpStatusCode.NotFound)]
        [InlineData("abc", HttpStatusCode.BadRequest)]
        public async Task Get_RejectsAnUnknownOrInvalidId(string id, HttpStatusCode expected)
        {
            Assert.Equal(expected, (await client.GetAsync($"/api/Users/{id}")).StatusCode);
        }

        // Current behaviour: the server fails (500) instead of answering 404.
        [Fact]
        public async Task Put_Returns500_WhenUserIsMissing()
        {
            var response = await client.PutAsJsonAsync($"/api/Users/{int.MaxValue}", NewUser());

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        }

        [Theory]
        [InlineData("email", "not-an-email")]
        [InlineData("email", null)]
        [InlineData("email", "")]
        [InlineData("password", null)]
        [InlineData("password", "")]
        [InlineData("firstName", null)]
        [InlineData("firstName", "")]
        [InlineData("lastName", null)]
        [InlineData("lastName", "")]
        public async Task PostAndPut_Return400AndChangeNothing_WhenAFieldIsInvalid(string field, string? value)
        {
            await AssertPostAndPutReturn(HttpStatusCode.BadRequest, field, value);
        }

        // Current behaviour: text longer than the 50-character columns passes validation,
        // and the database then rejects it, so the server fails (500) instead of answering 400.
        [Theory]
        [InlineData("email")]
        [InlineData("password")]
        [InlineData("firstName")]
        [InlineData("lastName")]
        public async Task PostAndPut_Return500AndChangeNothing_WhenTextIsLongerThan50(string field)
        {
            var text = field == "email" ? new string('a', 42) + "@test.com" : new string('a', 51);

            await AssertPostAndPutReturn(HttpStatusCode.InternalServerError, field, text);
        }

        [Theory]
        [InlineData(null, Password)]
        [InlineData("not-an-email", Password)]
        [InlineData("dana@test.com", null)]
        [InlineData("dana@test.com", "")]
        public async Task Login_Returns400_WhenInputIsInvalid(string? email, string? password)
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await Login(email, password)).StatusCode);
        }

        [Theory]
        [InlineData("/api/Users")]
        [InlineData("/api/Users/Login")]
        public async Task Post_RejectsBrokenOrNonJsonBodies(string url)
        {
            async Task<HttpStatusCode> Send(string body, string type) =>
                (await client.PostAsync(url, new StringContent(body, Encoding.UTF8, type))).StatusCode;

            Assert.Equal(HttpStatusCode.BadRequest, await Send("{ broken", "application/json"));
            Assert.Equal(HttpStatusCode.UnsupportedMediaType, await Send("text", "text/plain"));
        }
    }
}
