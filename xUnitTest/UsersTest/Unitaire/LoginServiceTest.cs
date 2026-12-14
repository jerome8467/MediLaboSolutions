using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Users.Database.Context;
using Users.Database.Entity;
using Users.Database.Repository;
using Users.Database.Repository.Interface;
using Users.Engine.Dto;
using Users.Engine.Models;
using Users.Engine.Service;
using Users.Engine.Service.Interface;
using Users.Engine.Service.Result;
using Users.Ressource;

namespace UsersTest.Unitaire
{
    public class LoginServiceTest : IDisposable
    {
        private readonly UsersDbContext _dbContext;
        private readonly IPasswordHasher<UserAccount> _passwordHasher;
        private readonly ServiceProvider _serviceProvider;
        private readonly ILoginRepository _loginRepository;
        private readonly ILoginService _loginService;
        private readonly ITestOutputHelper _output;

        public LoginServiceTest(ITestOutputHelper output)
        {
            _output = output;

            DbContextOptions<UsersDbContext> options = new DbContextOptionsBuilder<UsersDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;
            _dbContext = new UsersDbContext(options);
            _dbContext.Database.OpenConnection();
            _dbContext.Database.EnsureCreated();

            _passwordHasher = new PasswordHasher<UserAccount>();

            _dbContext.Users.Add(CreateValidUser("1", "Julien.Garnier1979", "Julien@Lyon79"));
            _dbContext.Users.Add(CreateValidUser("2", "Sophie.Renard1990", "Sophie@Nantes90"));
            _dbContext.Roles.Add(new IdentityRole { Id = "1", Name = "Praticien", NormalizedName = "PRATICIEN" });
            _dbContext.UserRoles.Add(new IdentityUserRole<string> { UserId = "1", RoleId = "1" });
            _dbContext.SaveChanges();

            Dictionary<string, string?> inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "TresLongueCleDeTestTemporairePourUnitTest123456789" },
                { "Jwt:Issuer", "MediLabo.Users" },
                { "Jwt:Audience", "MediLabo.Api" },
                { "Jwt:ExpireMinutes", "60" }
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
            TokenService tokenService = new TokenService(configuration);

            ServiceCollection services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<UsersDbContext>(_dbContext);
            services.AddIdentityCore<UserAccount>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<UsersDbContext>();
            _serviceProvider = services.BuildServiceProvider();
            UserManager<UserAccount> userManager = _serviceProvider.GetRequiredService<UserManager<UserAccount>>();

            _loginRepository = new LoginRepository(userManager);
            _loginService = new LoginService(tokenService, _loginRepository);
        }

        public UserAccount CreateValidUser(string id, string username, string password)
        {
            UserAccount user = new UserAccount
            {
                Id = id,
                UserName = username,
                NormalizedUserName = username.ToUpperInvariant(),
                FirstName = "Test",
                LastName = "Test"
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            return user;
        }

        public void Dispose()
        {
            _serviceProvider.Dispose();
            _dbContext.Database.CloseConnection();
            _dbContext.Dispose();
        }

        [Fact]
        public async Task Service_LogginUser()
        {
            // ARRANGE
            LoginModel loginModel = new LoginModel
            {
                Username = "Julien.Garnier1979",
                Password = "Julien@Lyon79"
            };

            // ACT
            ServiceResult<UserProfilDto> result = await _loginService.LogginUser(loginModel);

            // ASSERT
            _output.WriteLine($"{result.Data?.UserName} - {result.Data?.FirstName} - {result.Data?.LastName} - {result.Data?.Role}");
            Assert.NotNull(result.Data);
            Assert.Equal("Praticien", result.Data?.Role);
            Assert.False(string.IsNullOrEmpty(result.Data?.Token));
        }

        [Fact]
        public async Task Service_LogginUser_WrongPassword()
        {
            // ARRANGE
            LoginModel loginModel = new LoginModel
            {
                Username = "Julien.Garnier1979",
                Password = "Julien@Lyon00"
            };

            // ACT
            ServiceResult<UserProfilDto> result = await _loginService.LogginUser(loginModel);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.Equal(UserRessource.InvalidCredentials, result.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task Service_LogginUser_UnknownUser()
        {
            // ARRANGE
            LoginModel loginModel = new LoginModel
            {
                Username = "Paul.Martin1990",
                Password = "Paul@Rennes90"
            };

            // ACT
            ServiceResult<UserProfilDto> result = await _loginService.LogginUser(loginModel);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.Equal(UserRessource.InvalidCredentials, result.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task Service_LogginUser_NoRole()
        {
            // ARRANGE
            LoginModel loginModel = new LoginModel
            {
                Username = "Sophie.Renard1990",
                Password = "Sophie@Nantes90"
            };

            // ACT
            ServiceResult<UserProfilDto> result = await _loginService.LogginUser(loginModel);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.Equal(UserRessource.RoleNotAssigned, result.Errors[0].ErrorMessage);
        }
    }
}