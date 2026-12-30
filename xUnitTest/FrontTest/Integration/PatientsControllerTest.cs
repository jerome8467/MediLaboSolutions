using FrontTest.Integration.Outils;
using System.Net;

namespace FrontTest.Integration
{
    public class PatientsControllerTest : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public PatientsControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_Index()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Claire.Morel1984", "Lyon#2026");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Morel", content);
            Assert.Contains("Garnier", content);
        }

        [Fact]
        public async Task Controller_Details_Organisateur()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Claire.Morel1984", "Lyon#2026");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/Details/3", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Renard", content);
            Assert.DoesNotContain("Historique", content);
            Assert.DoesNotContain("Risque de diabète", content);
        }

        [Fact]
        public async Task Controller_Details_Praticien()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Julien.Garnier1979", "Paris#2026");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/Details/3", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Renard", content);
            Assert.Contains("Historique", content);
            Assert.Contains("En danger", content);
        }

        [Fact]
        public async Task Controller_Details_NotFound()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Claire.Morel1984", "Lyon#2026");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/Details/99", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {response.Headers.Location}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Patients", response.Headers.Location!.ToString());
        }

        [Fact]
        public async Task Controller_Create()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Claire.Morel1984", "Lyon#2026");

            HttpResponseMessage page = await client.GetAsync("/Patients", TestContext.Current.CancellationToken);
            string html = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "FirstName", "Sophie" },
                { "LastName", "Renard" },
                { "Birthday", "1990-07-14" },
                { "Gender", "Female" },
                { "Street", "5 Rue des Lilas" },
                { "PostalCode", "69003" },
                { "City", "Lyon" },
                { "PhoneNumber", "+33 6 12 34 56 78" },
                { "returnUrl", "/Patients" },
                { "__RequestVerificationToken", CustomWebApplicationFactory.GetAntiForgeryToken(html) }
            });

            // ACT
            HttpResponseMessage response = await client.PostAsync("/Patients/Create", form, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {response.Headers.Location}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Patients/Details/3", response.Headers.Location!.ToString());
        }

        [Fact]
        public async Task Controller_Create_InvalidModel()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Claire.Morel1984", "Lyon#2026");

            HttpResponseMessage page = await client.GetAsync("/Patients", TestContext.Current.CancellationToken);
            string html = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "FirstName", "Sophie" },
                { "LastName", "" },
                { "Birthday", "1990-07-14" },
                { "Gender", "Female" },
                { "returnUrl", "/Patients" },
                { "__RequestVerificationToken", CustomWebApplicationFactory.GetAntiForgeryToken(html) }
            });

            // ACT
            HttpResponseMessage response = await client.PostAsync("/Patients/Create", form, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {response.Headers.Location}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Patients", response.Headers.Location!.ToString());
        }
    }
}
