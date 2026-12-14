using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Users.Database.Context;
using Users.Engine.Dto;
using Users.Engine.Models;
using UsersTest.Integration.Outils;

namespace UsersTest.Integration
{
    public class LoginControllerTest : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly UsersDbContext _dbContext;
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public LoginControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            DbContextOptions<UsersDbContext> options = new DbContextOptionsBuilder<UsersDbContext>()
                .UseSqlite(_connection)
                .Options;
            _dbContext = new UsersDbContext(options);
            _dbContext.Database.EnsureCreated();

            _factory = new CustomWebApplicationFactory(_connection);
        }

        public void Dispose()
        {
            _factory.Dispose();
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task Controller_Login_Praticien()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            IConfiguration configuration = _factory.Services.GetRequiredService<IConfiguration>();
            LoginModel model = new LoginModel
            {
                Username = "Julien.Garnier1979",
                Password = configuration["SeedPasswords:JulienGarnier"]!
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Login/Access", model, TestContext.Current.CancellationToken);
            UserProfilDto? user = await response.Content.ReadFromJsonAsync<UserProfilDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {user?.UserName} - {user?.FirstName} - {user?.LastName} - {user?.Role}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(user);
            Assert.Equal("Praticien", user!.Role);
            Assert.False(string.IsNullOrEmpty(user.Token));
        }

        [Fact]
        public async Task Controller_Login_Organisateur()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            IConfiguration configuration = _factory.Services.GetRequiredService<IConfiguration>();
            LoginModel model = new LoginModel
            {
                Username = "Claire.Morel1984",
                Password = configuration["SeedPasswords:ClaireMorel"]!
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Login/Access", model, TestContext.Current.CancellationToken);
            UserProfilDto? user = await response.Content.ReadFromJsonAsync<UserProfilDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {user?.UserName} - {user?.FirstName} - {user?.LastName} - {user?.Role}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(user);
            Assert.Equal("Organisateur", user!.Role);
            Assert.False(string.IsNullOrEmpty(user.Token));
        }

        [Fact]
        public async Task Controller_Login_WrongPassword()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            LoginModel model = new LoginModel
            {
                Username = "Julien.Garnier1979",
                Password = "Mauvais@Passe99"
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Login/Access", model, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Contains("Identifiants incorrects.", content);
        }

        [Fact]
        public async Task Controller_Login_UnknownUser()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            LoginModel model = new LoginModel
            {
                Username = "Paul.Martin1990",
                Password = "Paul@Rennes90"
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Login/Access", model, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Contains("Identifiants incorrects.", content);
        }

        [Fact]
        public async Task Controller_Login_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            LoginModel model = new LoginModel
            {
                Username = "Julien.Garnier1979",
                Password = ""
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Login/Access", model, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("Le mot de passe est obligatoire.", content);
        }
    }
}