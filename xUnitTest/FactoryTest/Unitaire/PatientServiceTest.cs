using Factory.Engine.Dto;
using Factory.Engine.Enums;
using Factory.Engine.Models.Patient;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Logger;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Unitaire
{
    public class PatientServiceTest
    {
        private readonly IPatientService _patientService;
        private readonly string _token = "Bearer eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public PatientServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());

            _patientService = new PatientService(httpClient, logger);
        }

        [Fact]
        public async Task Service_GetAllPatients()
        {
            // ARRANGE
            PatientsFiltreModel filtre = new PatientsFiltreModel
            {
                Page = 1,
                PageSize = 10
            };

            // ACT
            HttpResponseMessage result = await _patientService.GetAllPatients(filtre, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Contains("Morel", content);
            Assert.Contains("Garnier", content);
        }

        [Fact]
        public async Task Service_GetAllPatients_NotFound()
        {
            // ARRANGE
            PatientsFiltreModel filtre = new PatientsFiltreModel
            {
                LastName = "Lefebvre"
            };

            // ACT
            HttpResponseMessage result = await _patientService.GetAllPatients(filtre, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Contains("Patient introuvable.", content);
        }

        [Fact]
        public async Task Service_GetPatientById()
        {
            // ACT
            HttpResponseMessage result = await _patientService.GetPatientById(3, _token);
            PatientDto? patient = await result.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("Renard", patient!.LastName);
            Assert.Equal(new DateOnly(1990, 7, 14), patient.Birthday);
            Assert.Equal(Genders.Female, patient.Gender.GenderValue);
        }

        [Fact]
        public async Task Service_GetPatientById_NotFound()
        {
            // ACT
            HttpResponseMessage result = await _patientService.GetPatientById(99, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Contains("Patient introuvable.", content);
        }

        [Fact]
        public async Task Service_AddPatient()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female,
                Address = "5 Rue des Lilas, 69003 Lyon",
                PhoneNumber = "+33 6 12 34 56 78"
            };

            // ACT
            HttpResponseMessage result = await _patientService.AddPatient(model, _token);
            PatientDto? patient = await result.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal(3, patient!.Id);
        }

        [Fact]
        public async Task Service_AddPatient_InvalidModel()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage result = await _patientService.AddPatient(model, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("Le nom est obligatoire.", content);
        }

        [Fact]
        public async Task Service_UpdatePatient()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female,
                Address = "5 Rue des Lilas, 69003 Lyon",
                PhoneNumber = "+33 6 12 34 56 78"
            };

            // ACT
            HttpResponseMessage result = await _patientService.UpdatePatient(model, 3, _token);
            PatientDto? patient = await result.Content.ReadFromJsonAsync<PatientDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(patient);
            Assert.Equal("5 Rue des Lilas, 69003 Lyon", patient!.Address);
        }

        [Fact]
        public async Task Service_UpdatePatient_InvalidModel()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage result = await _patientService.UpdatePatient(model, 3, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("Le nom est obligatoire.", content);
        }

        [Fact]
        public async Task Service_UpdatePatient_NotFound()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            HttpResponseMessage result = await _patientService.UpdatePatient(model, 99, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Contains("Patient introuvable.", content);
        }
    }
}
