using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace UnitTests
{
    public class PasswordControllerTests
    {
        [Fact]
        public void Post_Returns200WithTheScore()
        {
            var service = new Mock<IPasswordService>(MockBehavior.Strict);
            service.Setup(s => s.GetPassword("pw")).Returns(3);

            var ok = Assert.IsType<OkObjectResult>(new PasswordController(service.Object).Post("pw").Result);

            Assert.Equal(3, ok.Value);
        }
    }
}
