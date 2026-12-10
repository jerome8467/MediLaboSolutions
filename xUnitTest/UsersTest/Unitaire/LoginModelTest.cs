using System.ComponentModel.DataAnnotations;
using Users.Engine.Models;

namespace UsersTest.Unitaire
{
    public class LoginModelTest
    {
        private string UsernameOk = "Julien.Garnier1979";
        private string PasswordOk = "Soleil#2025";

        private List<string> TryValidateLogin(LoginModel model)
        {
            ValidationContext context = new ValidationContext(model);
            List<ValidationResult> result = new List<ValidationResult>();
            Validator.TryValidateObject(model, context, result, true);

            List<string> memberNames = new List<string>();
            foreach (ValidationResult error in result)
            {
                foreach (string memberName in error.MemberNames)
                {
                    memberNames.Add(memberName);
                }
            }
            return memberNames;
        }

        [Fact]
        public void Login_with_AllEmpty()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = "",
                Password = ""
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.Contains("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void Login_with_AllValid()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = PasswordOk
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.DoesNotContain("Password", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void Login_with_UsernameEmpty()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = "",
                Password = PasswordOk
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.Contains("Username", result);
            Assert.DoesNotContain("Password", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Login_with_PasswordEmpty()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = ""
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Login_with_PasswordTooShort()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = "So#2025"
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Login_with_PasswordWithoutUppercase()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = "soleil#2025"
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Login_with_PasswordWithoutDigit()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = "Soleil#abcd"
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Login_with_PasswordWithoutSymbol()
        {
            // ARRANGE
            LoginModel model = new LoginModel
            {
                Username = UsernameOk,
                Password = "Soleil2025"
            };

            // ACT
            List<string> result = TryValidateLogin(model);

            // ASSERT
            Assert.DoesNotContain("Username", result);
            Assert.Contains("Password", result);
            Assert.Equal(1, result?.Count);
        }
    }
}