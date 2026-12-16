using Front.Engine.Service;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models;
using Front.Ressource;
using FrontTest.FalseService;
using FrontTest.FalseService.Login;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;

namespace FrontTest.Unitaire
{
    public class LoginServiceTest
    {
        private readonly ILoginService _loginService;
        private readonly ITestOutputHelper _output;

        public LoginServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalseLoginService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            _loginService = new LoginService(httpClient, NullLogger<LoginService>.Instance);
        }

        [Fact]
        public async Task Service_Login()
        {
            // ARRANGE
            LoginViewModel model = new LoginViewModel
            {
                Username = "Claire.Morel1984",
                Password = "Lyon#2026"
            };

            // ACT
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await _loginService.Login(model);

            // ASSERT
            foreach (Claim claim in result.Data!.Claims)
            {
                _output.WriteLine($"{claim.Type} : {claim.Value}");
            }

            Assert.Null(result.Error);
            Assert.Equal("Claire.Morel1984", result.Data.FindFirst(ClaimTypes.Name)!.Value);
            Assert.Equal("Organisateur", result.Data.FindFirst(ClaimTypes.Role)!.Value);
            Assert.Equal("eyJ-faux-jeton-1", result.Data.FindFirst("Token")!.Value);
        }

        [Fact]
        public async Task Service_Login_InvalidCredentials()
        {
            // ARRANGE
            LoginViewModel model = new LoginViewModel
            {
                Username = "Claire.Morel1984",
                Password = "Faux#0000"
            };

            // ACT
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await _loginService.Login(model);

            // ASSERT
            _output.WriteLine($"General : {result.Error?.General}");

            Assert.Null(result.Data);
            Assert.Equal("Identifiant ou mot de passe incorrect.", result.Error!.General);
            Assert.Null(result.Error.Username);
            Assert.Null(result.Error.Password);
        }

        [Fact]
        public async Task Service_Login_EmptyUsername()
        {
            // ARRANGE
            LoginViewModel model = new LoginViewModel
            {
                Username = "",
                Password = "Lyon#2026"
            };

            // ACT
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await _loginService.Login(model);

            // ASSERT
            _output.WriteLine($"Username : {result.Error?.Username}");

            Assert.Null(result.Data);
            Assert.Equal("L'identifiant est obligatoire.", result.Error!.Username);
            Assert.Null(result.Error.General);
        }

        [Fact]
        public async Task Service_Login_ServerError()
        {
            // ARRANGE
            LoginViewModel model = new LoginViewModel
            {
                Username = "Serveur.Panne",
                Password = "Lyon#2026"
            };

            // ACT
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await _loginService.Login(model);

            // ASSERT
            _output.WriteLine($"General : {result.Error?.General}");

            Assert.Null(result.Data);
            Assert.Equal(LoginRessource.ServiceUnavailable, result.Error!.General);
        }

        [Fact]
        public async Task Service_Login_Unavailable()
        {
            // ARRANGE
            HttpClient httpClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            ILoginService loginService = new LoginService(httpClient, NullLogger<LoginService>.Instance);

            LoginViewModel model = new LoginViewModel
            {
                Username = "Claire.Morel1984",
                Password = "Lyon#2026"
            };

            // ACT
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await loginService.Login(model);

            // ASSERT
            _output.WriteLine($"General : {result.Error?.General}");

            Assert.Null(result.Data);
            Assert.Equal(LoginRessource.ServiceUnavailable, result.Error!.General);
        }
    }
}
