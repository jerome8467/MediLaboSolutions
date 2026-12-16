using FrontTest.Integration.Outils;
using System.Net;

namespace FrontTest.Integration
{
    public class LoginControllerTest : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public LoginControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_Patients_WithoutCookie()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientNotLoggedIn();

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {response.Headers.Location}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Login", response.Headers.Location!.ToString());
        }

        [Fact]
        public async Task Controller_Login()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientNotLoggedIn();

            HttpResponseMessage page = await client.GetAsync("/Login", TestContext.Current.CancellationToken);
            string html = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "Username", "Claire.Morel1984" },
                { "Password", "Lyon#2026" },
                { "__RequestVerificationToken", CustomWebApplicationFactory.GetAntiForgeryToken(html) }
            });

            // ACT
            HttpResponseMessage response = await client.PostAsync("/Login", form, TestContext.Current.CancellationToken);
            HttpResponseMessage patients = await client.GetAsync("/Patients", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"Login : {(int)response.StatusCode} - {response.Headers.Location}");
            _output.WriteLine($"Patients : {(int)patients.StatusCode}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Patients", response.Headers.Location!.ToString());
            Assert.Equal(HttpStatusCode.OK, patients.StatusCode);
        }

        [Fact]
        public async Task Controller_Login_InvalidCredentials()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientNotLoggedIn();

            HttpResponseMessage page = await client.GetAsync("/Login", TestContext.Current.CancellationToken);
            string html = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "Username", "Claire.Morel1984" },
                { "Password", "Faux#0000" },
                { "__RequestVerificationToken", CustomWebApplicationFactory.GetAntiForgeryToken(html) }
            });

            // ACT
            HttpResponseMessage response = await client.PostAsync("/Login", form, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Identifiant ou mot de passe incorrect.", content);
        }
    }
}
