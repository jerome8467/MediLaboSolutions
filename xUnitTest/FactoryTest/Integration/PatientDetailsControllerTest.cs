using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Enums;
using FactoryTest.Integration.Outils;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Integration
{
    public class PatientDetailsControllerTest : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public PatientDetailsControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_GetPatientDetailsById_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();

            // ACT
            HttpResponseMessage response = await client.GetAsync("/PatientDetails/GetById/3", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetPatientDetailsById_Praticien()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/PatientDetails/GetById/3", TestContext.Current.CancellationToken);
            PatientForPraticienDto? patient = await response.Content.ReadFromJsonAsync<PatientForPraticienDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle} - {patient?.Historics?.Count} note(s) - {patient?.DiabeteResult?.DangerLevelTitle}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("Renard", patient!.LastName);
            Assert.Equal(2, patient.Historics?.Count);
            Assert.Equal(DangerLevel.Borderline, patient.DiabeteResult!.DangerLevelValue);
            Assert.Equal("Risque limité", patient.DiabeteResult.DangerLevelTitle);
        }

        [Fact]
        public async Task Controller_GetPatientDetailsById_Organisateur()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/PatientDetails/GetById/3", TestContext.Current.CancellationToken);
            string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Renard", content);
            Assert.DoesNotContain("historics", content);
            Assert.DoesNotContain("diabeteResult", content);
        }

        [Fact]
        public async Task Controller_GetPatientDetailsById_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/PatientDetails/GetById/99", TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Null(errors![0].Field);
            Assert.Equal("Patient introuvable.", errors[0].Message);
        }
    }
}