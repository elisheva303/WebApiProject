using Service;

namespace UnitTests
{
    public class PasswordServiceTests
    {
        [Theory]
        [InlineData("123456", 0)]
        [InlineData("password", 0)]
        [InlineData("xK9#mQ2$vL7!pR4z", 4)]
        public void GetPassword_ScoresThePassword(string password, int score)
        {
            Assert.Equal(score, new PasswordService().GetPassword(password));
        }
    }
}
