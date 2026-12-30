using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Enums;
using Factory.Engine.Models.Patient;
using Factory.Ressource;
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
            PatientsListDto? patientsList = await response.Content.ReadFromJsonAsync<PatientsListDto>(TestContext.Current.CancellationToken);

            // ASSERT
            foreach (PatientsListDto.PatientItem patient in patientsList!.Patients)
            {
                _output.WriteLine($"{(int)response.StatusCode} - {patient.Id} - {patient.FirstName} - {patient.LastName}");
            }
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, patientsList.TotalCount);
            Assert.Equal("Morel", patientsList.Patients[0].LastName);
            Assert.Equal("Garnier", patientsList.Patients[1].LastName);
        }

        [Fact]
        public async Task Controller_GetAllPatients_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList?LastName=Lefebvre", TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Null(errors![0].Field);
            Assert.Equal("Patient introuvable.", errors[0].Message);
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
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("LastName", errors![0].Field);
            Assert.Equal("Le nom est obligatoire.", errors[0].Message);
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
                Street = "5 Rue des Lilas",
                PostalCode = "69003",
                City = "Lyon"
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
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("Patient introuvable.", errors![0].Message);
        }

        [Fact]
        public async Task Controller_GetAllPatients_InvalidPage()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT : "abc" cannot be converted into a page number
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList?Page=abc", TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("Page", errors![0].Field);
            Assert.Equal(FactoryRessource.InvalidValue, errors[0].Message);
        }
    }
}
