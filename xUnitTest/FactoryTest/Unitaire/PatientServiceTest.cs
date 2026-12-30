using Factory.Engine.Dto.Patient;
using Factory.Engine.Enums;
using Factory.Engine.Models.Patient;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using Factory.Ressource;
using FactoryTest.FalseService;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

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

            _patientService = new PatientService(httpClient, logger, new ErrorService(), NullLogger<PatientService>.Instance);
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
            ServiceResult<PatientsListDto> result = await _patientService.GetAllPatients(filtre, _token);

            // ASSERT
            foreach (PatientsListDto.PatientItem patient in result.Data!.Patients)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
            }
            _output.WriteLine($"TotalCount : {result.Data.TotalCount} - TotalPages : {result.Data.TotalPages}");

            Assert.Null(result.Errors);
            Assert.Equal(2, result.Data.Patients.Count);
            Assert.Equal(2, result.Data.TotalCount);
            Assert.Equal(1, result.Data.TotalPages);

            PatientsListDto.PatientItem claire = result.Data.Patients[0];
            Assert.Equal("Morel", claire.LastName);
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
            ServiceResult<PatientsListDto> result = await _patientService.GetAllPatients(filtre, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Single(result.Errors!);
            Assert.Null(result.Errors![0].Field);
            Assert.Equal("Patient introuvable.", result.Errors[0].Message);
        }

        [Fact]
        public async Task Service_GetPatientById()
        {
            // ACT
            ServiceResult<PatientDto> result = await _patientService.GetPatientById(3, _token);

            // ASSERT
            PatientDto? patient = result.Data;
            _output.WriteLine($"{patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Null(result.Errors);
            Assert.NotNull(patient);
            Assert.Equal("Renard", patient!.LastName);
            Assert.Equal(new DateOnly(1990, 7, 14), patient.Birthday);
            Assert.Equal(Genders.Female, patient.Gender.GenderValue);
        }

        [Fact]
        public async Task Service_GetPatientById_NotFound()
        {
            // ACT
            ServiceResult<PatientDto> result = await _patientService.GetPatientById(99, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Patient introuvable.", result.Errors![0].Message);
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
                Street = "5 Rue des Lilas",
                PostalCode = "69003",
                City = "Lyon",
                PhoneNumber = "+33 6 12 34 56 78"
            };

            // ACT
            ServiceResult<PatientDto> result = await _patientService.AddPatient(model, _token);

            // ASSERT
            PatientDto? patient = result.Data;
            _output.WriteLine($"{patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Null(result.Errors);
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
            ServiceResult<PatientDto> result = await _patientService.AddPatient(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("LastName", result.Errors![0].Field);
            Assert.Equal("Le nom est obligatoire.", result.Errors[0].Message);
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
                Street = "5 Rue des Lilas",
                PostalCode = "69003",
                City = "Lyon",
                PhoneNumber = "+33 6 12 34 56 78"
            };

            // ACT
            ServiceResult<PatientDto> result = await _patientService.UpdatePatient(model, 3, _token);

            // ASSERT
            PatientDto? patient = result.Data;
            _output.WriteLine($"{patient?.Id} - {patient?.FirstName} - {patient?.LastName} - {patient?.Birthday} - {patient?.Gender.GenderTitle}");
            Assert.Null(result.Errors);
            Assert.NotNull(patient);
            Assert.Equal("5 Rue des Lilas", patient!.Street);
            Assert.Equal("69003", patient.PostalCode);
            Assert.Equal("Lyon", patient.City);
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
            ServiceResult<PatientDto> result = await _patientService.UpdatePatient(model, 3, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("LastName", result.Errors![0].Field);
            Assert.Equal("Le nom est obligatoire.", result.Errors[0].Message);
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
            ServiceResult<PatientDto> result = await _patientService.UpdatePatient(model, 99, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Patient introuvable.", result.Errors![0].Message);
        }

        [Fact]
        public async Task Service_GetPatientById_Unavailable()
        {
            // ARRANGE : Patients stopped
            HttpClient httpClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());
            IPatientService patientService = new PatientService(httpClient, logger, new ErrorService(), NullLogger<PatientService>.Instance);

            // ACT
            ServiceResult<PatientDto> result = await patientService.GetPatientById(3, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(503, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal(FactoryRessource.PatientsUnavailable, result.Errors![0].Message);
        }
    }
}
