using FrontTest.Integration.Outils;
using System.Net;

namespace FrontTest.Integration
{
    public class HistoricControllerTest : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public HistoricControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_Create()
        {
            // ARRANGE
            HttpClient client = await _factory.CreateClientLoggedIn("Julien.Garnier1979", "Paris#2026");

            HttpResponseMessage page = await client.GetAsync("/Patients/Details/3", TestContext.Current.CancellationToken);
            string html = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            FormUrlEncodedContent form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "PatientId", "3" },
                { "Commentary", "La patiente signale des vertiges en se levant le matin." },
                { "returnUrl", "/Patients/Details/3" },
                { "__RequestVerificationToken", CustomWebApplicationFactory.GetAntiForgeryToken(html) }
            });

            // ACT
            HttpResponseMessage response = await client.PostAsync("/Historic/Create", form, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {response.Headers.Location}");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Patients/Details/3", response.Headers.Location!.ToString());
        }
    }
}
