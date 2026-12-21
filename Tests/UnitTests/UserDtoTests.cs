using DTOs;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace UnitTests
{
    /// <summary>Input validation of UserDtoPost and LoginUser.</summary>
    public class UserDtoTests
    {
        private static readonly ServiceProvider services =
            new ServiceCollection().AddLogging().AddControllers().Services.BuildServiceProvider();

        // Runs the same validator that [ApiController] uses before an action is called.
        private static string[] InvalidFields(object model)
        {
            var context = new ActionContext { HttpContext = new DefaultHttpContext { RequestServices = services } };
            services.GetRequiredService<IObjectModelValidator>().Validate(context, null, "", model);
            return context.ModelState.Where(e => e.Value!.Errors.Count > 0).Select(e => e.Key).ToArray();
        }

        private static UserDtoPost WithField(string field, string? value)
        {
            var valid = new UserDtoPost("dana@test.com", "pw", "Dana", "Levi");
            return field switch
            {
                "Email" => valid with { Email = value! },
                "Password" => valid with { Password = value! },
                "FirstName" => valid with { FirstName = value! },
                "LastName" => valid with { LastName = value! },
                _ => throw new ArgumentException(field)
            };
        }

        private static string TextOfLength(string field, int length)
        {
            var end = field == "Email" ? "@test.com" : "";
            return new string('a', length - end.Length) + end;
        }

        [Fact]
        public void UserDtoPost_AcceptsHebrewNames()
        {
            Assert.Empty(InvalidFields(new UserDtoPost("dana@test.com", "pw", "דנה", "לוי")));
        }

        [Theory]
        [InlineData("Email")]
        [InlineData("Password")]
        [InlineData("FirstName")]
        [InlineData("LastName")]
        public void UserDtoPost_RejectsMissingOrBlankFields(string field)
        {
            foreach (var value in new[] { null, "", "   " })
                Assert.Equal(new[] { field }, InvalidFields(WithField(field, value)));
        }

        // Current behaviour: there is no length limit. The database columns hold 50 characters,
        // so longer text passes here and fails only when it is saved (see UsersApiTests).
        [Theory]
        [InlineData("Email")]
        [InlineData("Password")]
        [InlineData("FirstName")]
        [InlineData("LastName")]
        public void UserDtoPost_HasNoLengthLimit(string field)
        {
            Assert.Empty(InvalidFields(WithField(field, TextOfLength(field, 50))));
            Assert.Empty(InvalidFields(WithField(field, TextOfLength(field, 51))));
        }

        [Theory]
        [InlineData("plain")]
        [InlineData("@test.com")]
        [InlineData("dana@")]
        [InlineData("a@b@c")]
        public void UserDtoPost_RejectsInvalidEmail(string email)
        {
            Assert.Equal(new[] { "Email" }, InvalidFields(WithField("Email", email)));
        }

        [Theory]
        [InlineData("dana@test.com", "pw", null)]
        [InlineData(null, "pw", "Email")]
        [InlineData("plain", "pw", "Email")]
        [InlineData("dana@test.com", null, "Password")]
        [InlineData("dana@test.com", "", "Password")]
        public void LoginUser_IsValidated(string? email, string? password, string? invalidField)
        {
            var expected = invalidField == null ? Array.Empty<string>() : new[] { invalidField };

            Assert.Equal(expected, InvalidFields(new LoginUser { Email = email!, Password = password! }));
        }
    }
}
