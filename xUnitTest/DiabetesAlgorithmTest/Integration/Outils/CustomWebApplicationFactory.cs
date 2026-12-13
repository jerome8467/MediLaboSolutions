using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace DiabetesAlgorithmTest.Integration.Outils
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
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