using Front.Engine.Dto.Error;
using Front.Engine.Dto.Patient;
using Front.Engine.Enums;
using Front.Engine.Service;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Patient;
using Front.Ressource;
using FrontTest.FalseService;
using FrontTest.FalseService.Factory;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrontTest.Unitaire
{
    public class PatientServiceTest
    {
        private readonly IPatientService _patientService;
        private readonly string _token = "eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public PatientServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalseFactoryService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            _patientService = new PatientService(httpClient, NullLogger<PatientService>.Instance);
        }

        ///////////////// LIST /////////////////

        [Fact]
        public async Task Service_GetAllPatients()
        {
            // ARRANGE
            PatientsFiltreViewModel filtre = new PatientsFiltreViewModel();

            // ACT
            ServiceResult<PatientsListDto, List<ErrorDto>> result = await _patientService.GetAllPatients(filtre, _token);

            // ASSERT
            foreach (PatientsListDto.PatientItem patient in result.Data!.Patients)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
            }
            _output.WriteLine($"TotalCount : {result.Data.TotalCount} - TotalPages : {result.Data.TotalPages}");

            Assert.Null(result.Error);
            Assert.Equal(2, result.Data.Patients.Count);
            Assert.Equal(2, result.Data.TotalCount);
            Assert.Equal(1, result.Data.TotalPages);
            Assert.Equal("Morel", result.Data.Patients[0].LastName);
        }

        [Fact]
        public async Task Service_GetAllPatients_NotFound()
        {
            // ARRANGE
            PatientsFiltreViewModel filtre = new PatientsFiltreViewModel
            {
                LastName = "Inconnu"
            };

            // ACT
            ServiceResult<PatientsListDto, List<ErrorDto>> result = await _patientService.GetAllPatients(filtre, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Single(result.Error!);
            Assert.Null(result.Error![0].Field);
            Assert.Equal("Patient introuvable.", result.Error[0].Message);
        }

        ///////////////// CREATE /////////////////

        [Fact]
        public async Task Service_AddPatient()
        {
            // ARRANGE
            PatientViewModel patient = new PatientViewModel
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
            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.AddPatient(patient, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.FirstName} - {result.Data?.LastName} - {result.Data?.Gender.GenderTitle}");

            Assert.Null(result.Error);
            Assert.Equal(3, result.Data!.Id);
            Assert.Equal("Renard", result.Data.LastName);
            Assert.Equal(Genders.Female, result.Data.Gender.GenderValue);
        }

        [Fact]
        public async Task Service_AddPatient_InvalidModel()
        {
            // ARRANGE
            PatientViewModel patient = new PatientViewModel
            {
                FirstName = "Sophie",
                LastName = "",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.AddPatient(patient, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Equal("LastName", result.Error![0].Field);
            Assert.Equal("Le nom est obligatoire.", result.Error[0].Message);
        }

        ///////////////// UPDATE /////////////////

        [Fact]
        public async Task Service_UpdatePatient()
        {
            // ARRANGE
            PatientViewModel patient = new PatientViewModel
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
            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.UpdatePatient(patient, 3, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.LastName} - {result.Data?.Street} - {result.Data?.PostalCode} - {result.Data?.City}");

            Assert.Null(result.Error);
            Assert.Equal(3, result.Data!.Id);
            Assert.Equal("Renard", result.Data.LastName);
        }

        [Fact]
        public async Task Service_UpdatePatient_NotFound()
        {
            // ARRANGE
            PatientViewModel patient = new PatientViewModel
            {
                FirstName = "Sophie",
                LastName = "Renard",
                Birthday = new DateOnly(1990, 7, 14),
                Gender = Genders.Female
            };

            // ACT
            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.UpdatePatient(patient, 99, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Equal("Patient introuvable.", result.Error![0].Message);
        }

        ///////////////// DETAILS /////////////////

        [Fact]
        public async Task Service_GetPatientDetails()
        {
            // ACT
            ServiceResult<PatientForPraticienDto, List<ErrorDto>> result = await _patientService.GetPatientDetails(3, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.FirstName} - {result.Data?.LastName} - Notes : {result.Data?.Historics?.Count} - Risque : {result.Data?.DiabeteResult?.DangerLevelTitle}");

            Assert.Null(result.Error);
            Assert.Equal(3, result.Data!.Id);
            Assert.Single(result.Data.Historics!);
            Assert.Null(result.Data.HistoricsError);
            Assert.Equal(DangerLevel.InDanger, result.Data.DiabeteResult!.DangerLevelValue);
            Assert.Null(result.Data.DiabeteResultError);
        }

        [Fact]
        public async Task Service_GetPatientDetails_HistoricUnavailable()
        {
            // ACT
            ServiceResult<PatientForPraticienDto, List<ErrorDto>> result = await _patientService.GetPatientDetails(4, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.LastName}");
            _output.WriteLine($"HistoricsError : {result.Data?.HistoricsError}");
            _output.WriteLine($"DiabeteResultError : {result.Data?.DiabeteResultError}");

            Assert.Null(result.Error);
            Assert.Equal(4, result.Data!.Id);
            Assert.Null(result.Data.Historics);
            Assert.NotNull(result.Data.HistoricsError);
            Assert.Null(result.Data.DiabeteResult);
            Assert.NotNull(result.Data.DiabeteResultError);
        }

        [Fact]
        public async Task Service_GetPatientDetails_NotFound()
        {
            // ACT
            ServiceResult<PatientForPraticienDto, List<ErrorDto>> result = await _patientService.GetPatientDetails(99, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Equal("Patient introuvable.", result.Error![0].Message);
        }

        ///////////////// UNAVAILABLE /////////////////

        [Fact]
        public async Task Service_GetAllPatients_Unavailable()
        {
            // ARRANGE
            HttpClient httpClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            IPatientService patientService = new PatientService(httpClient, NullLogger<PatientService>.Instance);

            PatientsFiltreViewModel filtre = new PatientsFiltreViewModel();

            // ACT
            ServiceResult<PatientsListDto, List<ErrorDto>> result = await patientService.GetAllPatients(filtre, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Null(result.Error![0].Field);
            Assert.Equal(FrontRessource.ServerUnavailable, result.Error[0].Message);
        }
    }
}
