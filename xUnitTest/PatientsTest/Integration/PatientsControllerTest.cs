using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Patients.Database.Context;
using Patients.Database.Entity;
using Patients.Engine.Dto;
using Patients.Engine.Models;
using PatientsTest.Integration.Outils;
using System.Net;
using System.Net.Http.Json;

namespace PatientsTest.Integration
{
    public class PatientsControllerTest : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DatabaseContext _dbContext;
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public PatientsControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            DbContextOptions<DatabaseContext> options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseSqlite(_connection)
                .Options;
            _dbContext = new DatabaseContext(options);
            _dbContext.Database.EnsureCreated();

            _factory = new CustomWebApplicationFactory(_connection);
        }

        public void Dispose()
        {
            _factory.Dispose();
            _dbContext.Dispose();
            _connection.Dispose();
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
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetByList", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetPatientById_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetById/3", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetPatientById_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetById/3", TestContext.Current.CancellationToken);
            PatientDto? patient = await response.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("Inès", patient?.FirstName);
            Assert.Equal("Benali", patient?.LastName);
        }

        [Fact]
        public async Task Controller_GetPatientById_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Patients/GetById/999", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Controller_AddPatient_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            PatientModel patientModel = CreateModel.NewValidPatientModel("Marchand");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Patients/Create", patientModel, TestContext.Current.CancellationToken);
            int patientCount = await _dbContext.Patients.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patientCount} patient(s)");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal(20, patientCount);
        }

        [Fact]
        public async Task Controller_AddPatient_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            PatientModel patientModel = CreateModel.NewValidPatientModel("Marchand");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Patients/Create", patientModel, TestContext.Current.CancellationToken);
            PatientDto? patient = await response.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);
            int patientCount = await _dbContext.Patients.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle} - {patientCount} patient(s)");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("Marchand", patient?.LastName);
            Assert.Equal(21, patientCount);
        }

        [Fact]
        public async Task Controller_AddPatient_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            PatientModel patientModel = CreateModel.NewValidPatientModel("");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Patients/Create", patientModel, TestContext.Current.CancellationToken);
            int patientCount = await _dbContext.Patients.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patientCount} patient(s)");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(20, patientCount);
        }

        [Fact]
        public async Task Controller_UpdatePatient_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            PatientModel patientModel = CreateModel.NewValidPatientModel("Marchand");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/1", patientModel, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_UpdatePatient_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            PatientModel patientModel = CreateModel.NewValidPatientModel("Marchand");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/1", patientModel, TestContext.Current.CancellationToken);
            Patient patient = await _dbContext.Patients
                .AsNoTracking()
                .FirstAsync(p => p.Id == 1, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Marchand", patient.LastName);
        }

        [Fact]
        public async Task Controller_UpdatePatient_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            PatientModel patientModel = CreateModel.NewValidPatientModel("");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/1", patientModel, TestContext.Current.CancellationToken);
            Patient patient = await _dbContext.Patients
                .AsNoTracking()
                .FirstAsync(p => p.Id == 1, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("Laurent", patient.LastName);
        }

        [Fact]
        public async Task Controller_UpdatePatient_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            PatientModel patientModel = CreateModel.NewValidPatientModel("Marchand");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Patients/Update/999", patientModel, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}