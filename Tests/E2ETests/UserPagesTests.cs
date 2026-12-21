using System.Text.Json;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace E2ETests
{
    [Collection(E2ECollection.Name)]
    public class UserPagesTests : IAsyncLifetime
    {
        private const string Password = "Secret-Pw-1";

        // Current behaviour: Update.js uses variables that do not exist, so the update page always
        // throws this error when it loads. The update button still works.
        private const string UpdatePageLoadError = "ReferenceError: Email is not defined";

        private readonly E2EFixture fixture;
        private readonly List<string> scriptErrors = new();
        private readonly List<string> expectedErrors = new();
        private readonly string email = $"{Guid.NewGuid():N}@test.com";
        private IBrowserContext context = null!;
        private IPage page = null!;

        public UserPagesTests(E2EFixture fixture)
        {
            this.fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            context = await fixture.Browser.NewContextAsync(new BrowserNewContextOptions { BaseURL = fixture.BaseUrl });
            page = await context.NewPageAsync();
            page.PageError += (_, error) => scriptErrors.Add(error);
            await page.GotoAsync("home.html");
        }

        // Runs after every test: no page may throw a script error the test did not expect.
        public async Task DisposeAsync()
        {
            await context.DisposeAsync();
            Assert.DoesNotContain(scriptErrors, error => !expectedErrors.Any(error.StartsWith));
        }

        private async Task WaitForScriptError(string start)
        {
            for (var waited = 0; !scriptErrors.Any(e => e.StartsWith(start)); waited += 100)
            {
                Assert.True(waited < 15000, $"No script error starting with '{start}'. Errors: {string.Join(" | ", scriptErrors)}");
                await Task.Delay(100);
            }
        }

        /// <summary>Clicks a button and returns the text of the alert it opens.</summary>
        private async Task<string> ClickAndReadAlert(string onclick)
        {
            var alert = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            async void Accept(object? _, IDialog dialog)
            {
                await dialog.AcceptAsync();
                alert.TrySetResult(dialog.Message.Trim());
            }

            page.Dialog += Accept;
            try
            {
                await page.ClickAsync($"button[onclick='{onclick}']");
                return await alert.Task.WaitAsync(TimeSpan.FromSeconds(15));
            }
            finally
            {
                page.Dialog -= Accept;
            }
        }

        private async Task<string> Register(string userEmail, string password = Password)
        {
            await page.FillAsync("#regUserName", userEmail);
            await page.FillAsync("#regPassword", password);
            await page.FillAsync("#regFirstName", "Dana");
            await page.FillAsync("#regLastName", "Levi");
            return await ClickAndReadAlert("postdata()");
        }

        private async Task<string> Login(string password = Password)
        {
            await page.FillAsync("#UserName", email);
            await page.FillAsync("#Password", password);
            return await ClickAndReadAlert("login()");
        }

        private Task<string?> StoredUser() => page.EvaluateAsync<string?>("sessionStorage.getItem('user')");

        private async Task OpenUpdatePageAsLoggedInUser()
        {
            Assert.Equal("succses", await Register(email));
            Assert.Equal("succses", await Login());
            expectedErrors.Add(UpdatePageLoadError);
            await page.ClickAsync("a[href='UpDate.html']");
            await page.WaitForURLAsync("**/UpDate.html");
        }

        private async Task<string> Update(string userEmail)
        {
            await page.FillAsync("#emailupdate", userEmail);
            await page.FillAsync("#updatePassword", "New-Pw-2");
            await page.FillAsync("#updateFirstName", "Noa");
            await page.FillAsync("#updateLastName", "Cohen");
            return await ClickAndReadAlert("update()");
        }

        [Theory]
        [InlineData("not-an-email", Password)]
        [InlineData("dana@test.com", "")]
        public async Task Register_ShowsError_WhenInputIsInvalid(string userEmail, string password)
        {
            Assert.Equal("error", await Register(userEmail, password));
        }

        [Fact]
        public async Task RegisterAndLogin_RememberTheUserWithoutThePassword()
        {
            Assert.Equal("succses", await Register(email));
            Assert.Equal("succses", await Login());

            var json = await StoredUser();
            Assert.NotNull(json);
            using var user = JsonDocument.Parse(json);
            Assert.Equal("Dana", user.RootElement.GetProperty("firstName").GetString()?.TrimEnd());
            Assert.True(user.RootElement.GetProperty("id").GetInt32() > 0);
            Assert.DoesNotContain(Password, json);
        }

        [Fact]
        public async Task Login_ShowsErrorAndRemembersNothing_WhenPasswordIsWrong()
        {
            Assert.Equal("succses", await Register(email));

            Assert.Equal("Incorrect email or password", await Login("wrong"));
            Assert.Null(await StoredUser());
        }

        [Fact]
        public async Task PasswordMeter_ShowsTheStrength()
        {
            await page.FillAsync("#regPassword", "xK9#mQ2$vL7!pR4z");
            await ClickAndReadAlert("strongPassword()");
            await Expect(page.Locator("#graf")).ToHaveJSPropertyAsync("value", 4);

            await page.FillAsync("#regPassword", "123456");
            await ClickAndReadAlert("strongPassword()");
            await Expect(page.Locator("#graf")).ToHaveJSPropertyAsync("value", 0);
        }

        // Current behaviour, see UpdatePageLoadError.
        [Fact]
        public async Task UpdatePage_ThrowsAScriptErrorAndLeavesTheFieldsEmpty()
        {
            await OpenUpdatePageAsLoggedInUser();

            await WaitForScriptError(UpdatePageLoadError);
            await Expect(page.Locator("#updateFirstName")).ToHaveValueAsync("");
        }

        [Fact]
        public async Task Update_SavesTheNewDetails()
        {
            await OpenUpdatePageAsLoggedInUser();

            Assert.Equal("update success", await Update(email));

            await page.GotoAsync("home.html");
            Assert.Equal("succses", await Login("New-Pw-2"));
        }

        [Fact]
        public async Task Update_ShowsErrorAndKeepsTheOldDetails_WhenInputIsInvalid()
        {
            await OpenUpdatePageAsLoggedInUser();

            Assert.Equal("error", await Update("not-an-email"));

            await page.GotoAsync("home.html");
            Assert.Equal("succses", await Login());
        }

        // Current behaviour: with nobody logged in, the button fails with a script error and shows no message.
        [Fact]
        public async Task Update_FailsWithAScriptError_WhenNobodyIsLoggedIn()
        {
            const string noUserError = "TypeError: Cannot read properties of null";
            expectedErrors.AddRange(new[] { UpdatePageLoadError, noUserError });
            await page.GotoAsync("UpDate.html");

            await page.ClickAsync("button[onclick='update()']");

            await WaitForScriptError(noUserError);
        }
    }
}
