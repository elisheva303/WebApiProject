using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Tests.Shared;

namespace IntegrationTests
{
    /// <summary>
    /// Every call uses a new context, so values are really read from the database,
    /// and every test uses its own email, so tests do not affect each other.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    public class UserRepositoryTests
    {
        private const string Password = "Secret-Pw-1";

        private readonly TestDatabase database;

        public UserRepositoryTests(IntegrationFixture fixture)
        {
            database = fixture.Database;
        }

        private static User NewUser(string password = Password) => new()
        {
            Email = $"{Guid.NewGuid():N}@test.com",
            Password = password,
            FirstName = "Dana",
            LastName = "Levi"
        };

        private async Task<T> Run<T>(Func<UserRepository, Task<T>> action)
        {
            await using var context = database.CreateContext();
            return await action(new UserRepository(context));
        }

        private async Task Run(Func<UserRepository, Task> action)
        {
            await using var context = database.CreateContext();
            await action(new UserRepository(context));
        }

        private Task<User> Add(User user) => Run(r => r.AddUser(user));

        private Task<User?> GetById(int id) => Run(r => r.GetUserById(id));

        private Task<User?> FindByLogin(string email, string password) =>
            Run(r => r.GetUser(new LoginUser { Email = email, Password = password }));

        // The columns have a fixed length, so text comes back from the database padded with spaces.
        private static (string, string, string, string) Fields(User? user)
        {
            Assert.NotNull(user);
            return (user.Email.TrimEnd(), user.Password.TrimEnd(), user.FirstName.TrimEnd(), user.LastName.TrimEnd());
        }

        [Fact]
        public async Task AddUser_SavesEveryFieldAndCreatesAnId()
        {
            var input = NewUser();

            var added = await Add(input);

            Assert.True(added.Id > 0);
            Assert.Equal((input.Email, Password, "Dana", "Levi"), Fields(await GetById(added.Id)));
        }

        [Fact]
        public async Task AddUser_RejectsTextLongerThanTheColumn()
        {
            var user = NewUser();
            user.FirstName = new string('a', 51);

            await Assert.ThrowsAsync<DbUpdateException>(() => Add(user));
        }

        [Fact]
        public async Task GetUserById_ReturnsNull_WhenUserIsMissing()
        {
            Assert.Null(await GetById(int.MaxValue));
        }

        [Theory]
        [InlineData("Secret-Pw-1")]
        [InlineData("סיסמה-חזקה")]
        public async Task GetUser_FindsTheUserWithTheRightCredentials(string password)
        {
            var added = await Add(NewUser(password));

            Assert.Equal(added.Id, (await FindByLogin(added.Email, password))?.Id);
        }

        [Theory]
        [InlineData("wrong")]
        [InlineData("' OR '1'='1")]
        public async Task GetUser_ReturnsNull_WhenPasswordIsWrong(string password)
        {
            var added = await Add(NewUser());

            Assert.Null(await FindByLogin(added.Email, password));
        }

        [Fact]
        public async Task GetUser_ReturnsNull_WhenPasswordBelongsToAnotherUser()
        {
            var first = await Add(NewUser("First-Pw-1"));
            await Add(NewUser("Second-Pw-2"));

            Assert.Null(await FindByLogin(first.Email, "Second-Pw-2"));
        }

        [Fact]
        public async Task UpdateUser_ChangesEveryFieldOfOnlyTheRequestedUser()
        {
            var target = await Add(NewUser());
            var other = await Add(NewUser());
            var changed = NewUser("New-Pw-2");
            changed.Id = target.Id;
            changed.FirstName = "Noa";
            changed.LastName = "Cohen";

            await Run(r => r.UpdateUser(target.Id, changed));

            Assert.Equal((changed.Email, "New-Pw-2", "Noa", "Cohen"), Fields(await GetById(target.Id)));
            Assert.Equal((other.Email, Password, "Dana", "Levi"), Fields(await GetById(other.Id)));
        }

        // Current behaviour: updating a missing user throws instead of returning a result.
        [Fact]
        public async Task UpdateUser_Throws_WhenUserIsMissing()
        {
            var user = NewUser();
            user.Id = int.MaxValue;

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => Run(r => r.UpdateUser(user.Id, user)));
        }
    }
}
