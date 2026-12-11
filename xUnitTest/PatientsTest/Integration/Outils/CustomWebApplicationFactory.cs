using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Patients.Database.Context;
using System.Net.Http.Headers;

namespace PatientsTest.Integration.Outils
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory(SqliteConnection connection)
        {
            _connection = connection;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the SQL Server configuration of the microservice (EF Core 9+ registers two elements)
                ServiceDescriptor options = services.Single(d => d.ServiceType == typeof(DbContextOptions<DatabaseContext>));
                services.Remove(options);

                ServiceDescriptor optionsConfiguration = services.Single(d => d.ServiceType == typeof(IDbContextOptionsConfiguration<DatabaseContext>));
                services.Remove(optionsConfiguration);

                // Use the SQLite database of the test
                services.AddDbContext<DatabaseContext>(options => options.UseSqlite(_connection));
            });
        }

        public HttpClient CreateClientWithToken(string role)
        {
            HttpClient client = CreateClient();

            // Read Jwt settings from the configuration of the started microservice
            IConfiguration configuration = Services.GetRequiredService<IConfiguration>();
            string token = CreateToken.NewValidToken(configuration, role);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }
    }
}