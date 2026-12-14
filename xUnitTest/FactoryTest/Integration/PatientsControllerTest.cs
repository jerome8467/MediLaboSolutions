using Factory.Engine.Dto;
using Factory.Engine.Enums;
using Factory.Engine.Models.Patient;
using FactoryTest.Integration.Outils;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Integration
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
        public async Task Controller_GetAllPatients_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetAllPatients_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Morel", content);
            Assert.Contains("Garnier", content);
        }

        [Fact]
        public async Task Controller_GetAllPatients_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList?LastName=Lefebvre", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("Patient introuvable.", content);
        }

        [Fact]
        public async Task Controller_AddPatient_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Patients/Create", model, TestContext.Current.CancellationToken);
            PatientDto? patient = await response.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("Renard", patient!.LastName);
        }

        [Fact]
        public async Task Controller_AddPatient_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Patients/Create", model, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("Le nom est obligatoire.", content);
        }

        [Fact]
        public async Task Controller_UpdatePatient_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female,
                Address = "5 Rue des Lilas, 69003 Lyon"
            };

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/3", model, TestContext.Current.CancellationToken);
            PatientDto? patient = await response.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal(3, patient!.Id);
        }

        [Fact]
        public async Task Controller_UpdatePatient_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/99", model, TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("Patient introuvable.", content);
        }
    }
}