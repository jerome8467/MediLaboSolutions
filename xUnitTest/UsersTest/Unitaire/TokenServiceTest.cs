using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Users.Database.Entity;
using Users.Engine.Service;

namespace UsersTest.Unitaire
{
    public class TokenServiceTest
    {
        private readonly TokenService _tokenService;
        private readonly TokenValidationParameters _validationParameters;
        private readonly UserAccount _user;
        private readonly ITestOutputHelper _output;

        public TokenServiceTest(ITestOutputHelper output)
        {
            _output = output;

            Dictionary<string, string?> inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "CleDeTestPourUnitTestTresLonguePourP10MediLabo" },
                { "Jwt:Issuer", "MediLabo.Users" },
                { "Jwt:Audience", "MediLabo.Api" },
                { "Jwt:ExpireMinutes", "60" }
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
            _tokenService = new TokenService(configuration);

            // Same validation as Program.cs of the microservices
            _validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = "MediLabo.Users",
                ValidAudience = "MediLabo.Api",
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("CleDeTestPourUnitTestTresLonguePourP10MediLabo"))
            };

            _user = new UserAccount
            {
                Id = "1",
                UserName = "Julien.Garnier1979",
                FirstName = "Julien",
                LastName = "Garnier"
            };
        }

        [Fact]
        public void Service_GenerateToken_ValidToken()
        {
            // ACT
            string token = _tokenService.GenerateToken(_user, "Praticien");
            ClaimsPrincipal principal = new JwtSecurityTokenHandler()
                .ValidateToken(token, _validationParameters, out SecurityToken validatedToken);

            // ASSERT
            _output.WriteLine($"{principal.Identity?.Name} - {principal.FindFirst(ClaimTypes.Role)?.Value} - {principal.FindFirst(ClaimTypes.NameIdentifier)?.Value}");
            Assert.Equal("Julien.Garnier1979", principal.Identity?.Name);
            Assert.True(principal.IsInRole("Praticien"));
            Assert.Equal("1", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        }

        [Fact]
        public void Service_GenerateToken_Expiration()
        {
            // ACT
            string token = _tokenService.GenerateToken(_user, "Praticien");
            JwtSecurityToken jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

            // ASSERT
            _output.WriteLine($"{jwtToken.ValidTo}");
            Assert.InRange(jwtToken.ValidTo, DateTime.UtcNow.AddMinutes(59), DateTime.UtcNow.AddMinutes(61));
        }

        [Fact]
        public void Service_GenerateToken_WrongKey()
        {
            // ARRANGE
            TokenValidationParameters wrongParameters = _validationParameters.Clone();
            wrongParameters.IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("UneAutreCleQuiNeCorrespondPasDuToutALaBonne"));

            // ACT
            string token = _tokenService.GenerateToken(_user, "Praticien");

            // ASSERT
            SecurityTokenException exception = Assert.ThrowsAny<SecurityTokenException>(() =>
                new JwtSecurityTokenHandler().ValidateToken(token, wrongParameters, out SecurityToken validatedToken));
            _output.WriteLine(exception.Message);
        }
    }
}