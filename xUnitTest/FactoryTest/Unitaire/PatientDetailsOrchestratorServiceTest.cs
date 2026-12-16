using Factory.Engine.Dto.Patient;
using Factory.Engine.Enums;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using Factory.Ressource;
using FactoryTest.FalseService;
using FactoryTest.FalseService.DiabetesAlgorithm;
using FactoryTest.FalseService.Historic;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace FactoryTest.Unitaire
{
    public class PatientDetailsOrchestratorServiceTest
    {
        private readonly IPatientDetailsOrchestratorService _patientDetailsOrchestratorService;
        private readonly string _token = "Bearer eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public PatientDetailsOrchestratorServiceTest(ITestOutputHelper output)
        {
            _output = output;

            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());
            IErrorService errorService = new ErrorService();

            HttpClient patientsClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient historicClient = new HttpClient(new FalseHistoricService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient diabetesAlgorithmClient = new HttpClient(new FalseDiabetesAlgorithmService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IPatientService patientService = new PatientService(patientsClient, logger, errorService, NullLogger<PatientService>.Instance);
            IHistoricService historicService = new HistoricService(historicClient, logger, errorService, NullLogger<HistoricService>.Instance);
            IDiabetesAlgorithmService diabetesAlgorithmService = new DiabetesAlgorithmService(diabetesAlgorithmClient, logger, errorService, NullLogger<DiabetesAlgorithmService>.Instance);

            _patientDetailsOrchestratorService = new PatientDetailsOrchestratorService(
                patientService,
                historicService,
                diabetesAlgorithmService);
        }

        [Fact]
        public async Task Service_GetPatientDetailsById_Praticien()
        {
            // ACT
            ServiceResult<PatientDto> result = await _patientDetailsOrchestratorService.GetPatientDetailsById(3, "Praticien", _token);

            // ASSERT
            PatientForPraticienDto patient = Assert.IsType<PatientForPraticienDto>(result.Data);
            _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle} - {patient.Historics?.Count} note(s) - {patient.DiabeteResult?.DangerLevelTitle}");
            Assert.Null(result.Errors);

            Assert.Equal(3, patient.Id);
            Assert.Equal("Renard", patient.LastName);
            Assert.Equal(new DateOnly(1990, 7, 14), patient.Birthday);
            Assert.Equal(Genders.Female, patient.Gender.GenderValue);

            Assert.NotNull(patient.Historics);
            Assert.Equal(2, patient.Historics!.Count);
            Assert.All(patient.Historics, n => Assert.Equal(3, n.PatientId));

            Assert.Equal(DangerLevel.Borderline, patient.DiabeteResult!.DangerLevelValue);
            Assert.Equal("Risque limité", patient.DiabeteResult.DangerLevelTitle);
        }

        [Fact]
        public async Task Service_GetPatientDetailsById_Organisateur()
        {
            // ACT
            ServiceResult<PatientDto> result = await _patientDetailsOrchestratorService.GetPatientDetailsById(3, "Organisateur", _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.FirstName} - {result.Data?.LastName} - {result.Data?.Birthday} - {result.Data?.Gender.GenderTitle}");
            Assert.Null(result.Errors);
            Assert.NotNull(result.Data);
            Assert.IsNotType<PatientForPraticienDto>(result.Data);
            Assert.Equal(3, result.Data!.Id);
            Assert.Equal("Renard", result.Data.LastName);
        }

        [Fact]
        public async Task Service_GetPatientDetailsById_NotFound()
        {
            // ACT
            ServiceResult<PatientDto> result = await _patientDetailsOrchestratorService.GetPatientDetailsById(99, "Praticien", _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Patient introuvable.", result.Errors![0].Message);
        }

        [Fact]
        public async Task Service_GetPatientDetailsById_HistoricUnavailable()
        {
            // ARRANGE : Historic stopped, Patients and DiabetesAlgorithm available
            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());
            IErrorService errorService = new ErrorService();

            HttpClient patientsClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient historicClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient diabetesAlgorithmClient = new HttpClient(new FalseDiabetesAlgorithmService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IPatientDetailsOrchestratorService orchestratorService = new PatientDetailsOrchestratorService(
                new PatientService(patientsClient, logger, errorService, NullLogger<PatientService>.Instance),
                new HistoricService(historicClient, logger, errorService, NullLogger<HistoricService>.Instance),
                new DiabetesAlgorithmService(diabetesAlgorithmClient, logger, errorService, NullLogger<DiabetesAlgorithmService>.Instance));

            // ACT
            ServiceResult<PatientDto> result = await orchestratorService.GetPatientDetailsById(3, "Praticien", _token);

            // ASSERT
            PatientForPraticienDto patient = Assert.IsType<PatientForPraticienDto>(result.Data);
            _output.WriteLine($"{patient.Id} - {patient.LastName} - {patient.HistoricsError} - {patient.DiabeteResultError}");
            Assert.Null(result.Errors);
            Assert.Equal("Renard", patient.LastName);
            Assert.Null(patient.Historics);
            Assert.Equal(FactoryRessource.HistoricUnavailable, patient.HistoricsError);
            Assert.Null(patient.DiabeteResult);
            Assert.Equal(FactoryRessource.RiskNotCalculated, patient.DiabeteResultError);
        }

        [Fact]
        public async Task Service_GetPatientDetailsById_DiabeteUnavailable()
        {
            // ARRANGE : DiabetesAlgorithm stopped, Patients and Historic available
            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());
            IErrorService errorService = new ErrorService();

            HttpClient patientsClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient historicClient = new HttpClient(new FalseHistoricService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient diabetesAlgorithmClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IPatientDetailsOrchestratorService orchestratorService = new PatientDetailsOrchestratorService(
                new PatientService(patientsClient, logger, errorService, NullLogger<PatientService>.Instance),
                new HistoricService(historicClient, logger, errorService, NullLogger<HistoricService>.Instance),
                new DiabetesAlgorithmService(diabetesAlgorithmClient, logger, errorService, NullLogger<DiabetesAlgorithmService>.Instance));

            // ACT
            ServiceResult<PatientDto> result = await orchestratorService.GetPatientDetailsById(3, "Praticien", _token);

            // ASSERT
            PatientForPraticienDto patient = Assert.IsType<PatientForPraticienDto>(result.Data);
            _output.WriteLine($"{patient.Id} - {patient.LastName} - {patient.Historics?.Count} note(s) - {patient.DiabeteResultError}");
            Assert.Null(result.Errors);
            Assert.Equal("Renard", patient.LastName);
            Assert.Equal(2, patient.Historics!.Count);
            Assert.Null(patient.HistoricsError);
            Assert.Null(patient.DiabeteResult);
            Assert.Equal(FactoryRessource.DiabeteUnavailable, patient.DiabeteResultError);
        }
    }
}
