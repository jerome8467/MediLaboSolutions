using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Users.Database.Context;

namespace UsersTest.Integration.Outils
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
                ServiceDescriptor options = services.Single(d => d.ServiceType == typeof(DbContextOptions<UsersDbContext>));
                services.Remove(options);

                ServiceDescriptor optionsConfiguration = services.Single(d => d.ServiceType == typeof(IDbContextOptionsConfiguration<UsersDbContext>));
                services.Remove(optionsConfiguration);

                // Use the SQLite database of the test
                services.AddDbContext<UsersDbContext>(options => options.UseSqlite(_connection));
            });
        }
    }
}