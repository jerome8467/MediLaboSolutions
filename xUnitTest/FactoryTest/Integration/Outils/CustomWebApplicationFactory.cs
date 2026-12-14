using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using FactoryTest.FalseService.DiabetesAlgorithm;
using FactoryTest.FalseService.Historic;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace FactoryTest.Integration.Outils
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Replace the network handler of each microservice by its false service
                services.AddHttpClient<IPatientService, PatientService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalsePatientsService());

                services.AddHttpClient<IHistoricService, HistoricService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalseHistoricService());

                services.AddHttpClient<IDiabetesAlgorithmService, DiabetesAlgorithmService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalseDiabetesAlgorithmService());
            });
        }

        public HttpClient CreateClientWithToken(string role)
        {
            HttpClient client = CreateClient();

            // Read Jwt settings from the configuration of the started Factory
            IConfiguration configuration = Services.GetRequiredService<IConfiguration>();
            string token = CreateToken.NewValidToken(configuration, role);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }
    }
}