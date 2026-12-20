using Entities;
using Moq;
using Repositories;
using Service;

namespace UnitTests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> repository = new(MockBehavior.Strict);
        private readonly UserService service;

        public UserServiceTests()
        {
            service = new UserService(repository.Object);
        }

        [Fact]
        public async Task AddUser_ReturnsTheSavedUser()
        {
            var input = new User { FirstName = "Dana" };
            var saved = new User { Id = 7, FirstName = "Dana" };
            repository.Setup(r => r.AddUser(input)).ReturnsAsync(saved);

            Assert.Same(saved, await service.AddUser(input));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task GetUserById_ReturnsTheUserOrNull(bool exists)
        {
            var user = exists ? new User { Id = 7 } : null;
            repository.Setup(r => r.GetUserById(7)).ReturnsAsync(user);

            Assert.Same(user, await service.GetUserById(7));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task GetUser_ReturnsTheMatchingUserOrNull(bool matches)
        {
            var login = new LoginUser { Email = "dana@test.com", Password = "pw" };
            var user = matches ? new User { Id = 7 } : null;
            repository.Setup(r => r.GetUser(login)).ReturnsAsync(user);

            Assert.Same(user, await service.GetUser(login));
        }

        [Fact]
        public async Task UpdateUser_PassesTheUserToTheRepository()
        {
            var user = new User { Id = 7 };
            repository.Setup(r => r.UpdateUser(7, user)).Returns(Task.CompletedTask);

            await service.UpdateUser(7, user);

            repository.VerifyAll();
        }

        [Fact]
        public async Task RepositoryErrors_AreNotHidden()
        {
            repository.Setup(r => r.GetUserById(1)).ThrowsAsync(new InvalidOperationException("database error"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetUserById(1));
        }
    }
}
