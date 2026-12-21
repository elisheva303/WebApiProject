using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Service;
using WebApi.Controllers;

namespace UnitTests
{
    public class UsersControllerTests
    {
        private const string Password = "Secret-Pw-123";

        private readonly Mock<IUserService> service = new(MockBehavior.Strict);
        private readonly ListLogger<UsersController> logger = new();
        private readonly UsersController controller;

        public UsersControllerTests()
        {
            var mapper = new MapperConfiguration(c => c.AddProfile<WebApi.Mapper>()).CreateMapper();
            controller = new UsersController(service.Object, mapper, logger);
        }

        private static User SavedUser(int id) =>
            new() { Id = id, Email = "dana@test.com", Password = Password, FirstName = "Dana", LastName = "Levi" };

        private static UserDtoPost Input() => new("dana@test.com", Password, "Dana", "Levi");

        private static LoginUser Credentials() => new() { Email = "dana@test.com", Password = Password };

        [Fact]
        public async Task Get_Returns200WithTheUser()
        {
            service.Setup(s => s.GetUserById(5)).ReturnsAsync(SavedUser(5));

            var ok = Assert.IsType<OkObjectResult>((await controller.Get(5)).Result);

            Assert.Equal(new UserDtoGet(5, "Dana", "Levi"), ok.Value);
        }

        [Fact]
        public async Task Get_Returns404_WhenUserIsMissing()
        {
            service.Setup(s => s.GetUserById(99)).ReturnsAsync((User?)null);

            Assert.IsType<NotFoundResult>((await controller.Get(99)).Result);
        }

        [Fact]
        public async Task Post_SavesEveryFieldAndReturns201PointingToTheNewUser()
        {
            User? sent = null;
            service.Setup(s => s.AddUser(It.IsAny<User>())).Callback<User>(u => sent = u).ReturnsAsync(SavedUser(12));

            var created = Assert.IsType<CreatedAtActionResult>((await controller.Post(Input())).Result);

            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(12, created.RouteValues!["id"]);
            Assert.Equal(new UserDtoGet(12, "Dana", "Levi"), created.Value);
            Assert.NotNull(sent);
            Assert.Equal(("dana@test.com", Password, "Dana", "Levi"),
                (sent.Email, sent.Password, sent.FirstName, sent.LastName));
        }

        [Fact]
        public async Task Login_Returns200AndLogsTheIdWithoutThePassword()
        {
            var login = Credentials();
            service.Setup(s => s.GetUser(login)).ReturnsAsync(SavedUser(5));

            var ok = Assert.IsType<OkObjectResult>((await controller.Post(login)).Result);

            Assert.Equal(new UserDtoGet(5, "Dana", "Levi"), ok.Value);
            Assert.Equal((LogLevel.Information, "User 5 logged in"), Assert.Single(logger.Entries));
        }

        [Fact]
        public async Task Login_Returns404AndLogsAWarningWithoutThePassword_WhenCredentialsDoNotMatch()
        {
            var login = Credentials();
            service.Setup(s => s.GetUser(login)).ReturnsAsync((User?)null);

            Assert.IsType<NotFoundResult>((await controller.Post(login)).Result);

            var entry = Assert.Single(logger.Entries);
            Assert.Equal(LogLevel.Warning, entry.Level);
            Assert.DoesNotContain(Password, entry.Message);
        }

        [Fact]
        public async Task Put_Returns200AndUsesTheIdFromTheRoute()
        {
            service.Setup(s => s.UpdateUser(8, It.Is<User>(u => u.Id == 8 && u.FirstName == "Dana")))
                .Returns(Task.CompletedTask);

            Assert.IsType<OkResult>(await controller.Put(8, Input()));
            service.VerifyAll();
        }

        [Fact]
        public async Task Put_DoesNotHideServiceErrors()
        {
            service.Setup(s => s.UpdateUser(99, It.IsAny<User>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Put(99, Input()));
        }
    }
}
