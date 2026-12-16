using Front.Engine.Service;
using Front.Engine.Service.Interface;
using FrontTest.FalseService.Factory;
using FrontTest.FalseService.Login;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace FrontTest.Integration.Outils
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Replace the network handler of each service by its false service
                services.AddHttpClient<ILoginService, LoginService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalseLoginService());

                services.AddHttpClient<IPatientService, PatientService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalseFactoryService());

                services.AddHttpClient<IHistoricService, HistoricService>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FalseFactoryService());
            });
        }

        public HttpClient CreateClientNotLoggedIn()
        {
            // https : the authentication cookie is only sent over HTTPS (SecurePolicy.Always)
            // AllowAutoRedirect = false : the tests read the 302 and its Location
            return CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
        }

        public async Task<HttpClient> CreateClientLoggedIn(string username, string password)
        {
            HttpClient client = CreateClientNotLoggedIn();

            // Real login page : read the anti-forgery token, then send the form
            HttpResponseMessage page = await client.GetAsync("/Login");
            string html = await page.Content.ReadAsStringAsync();

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "Username", username },
                { "Password", password },
                { "__RequestVerificationToken", GetAntiForgeryToken(html) }
            });

            // The client keeps the authentication cookie for the next requests
            await client.PostAsync("/Login", form);

            return client;
        }

        public static string GetAntiForgeryToken(string html)
        {
            // <input name="__RequestVerificationToken" type="hidden" value="CfDJ8..." />
            Match match = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
            return match.Groups[1].Value;
        }
    }
}
