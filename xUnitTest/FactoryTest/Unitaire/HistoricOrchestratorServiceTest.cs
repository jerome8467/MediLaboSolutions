using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using FactoryTest.FalseService.Historic;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace FactoryTest.Unitaire
{
    public class HistoricOrchestratorServiceTest
    {
        private readonly IHistoricOrchestratorService _historicOrchestratorService;
        private readonly string _token = "Bearer eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public HistoricOrchestratorServiceTest(ITestOutputHelper output)
        {
            _output = output;

            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());
            IErrorService errorService = new ErrorService();

            HttpClient historicClient = new HttpClient(new FalseHistoricService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient patientsClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IHistoricService historicService = new HistoricService(historicClient, logger, errorService, NullLogger<HistoricService>.Instance);
            IPatientService patientService = new PatientService(patientsClient, logger, errorService, NullLogger<PatientService>.Instance);

            _historicOrchestratorService = new HistoricOrchestratorService(historicService, patientService);
        }

        [Fact]
        public async Task Service_CreateNoteAfterCheckPatientId()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            ServiceResult<NoteDto> result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);

            // ASSERT
            NoteDto? note = result.Data;
            _output.WriteLine($"{note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Null(result.Errors);
            Assert.NotNull(note);
            Assert.Equal(3, note!.PatientId);
            Assert.Null(note.ModificationDate);
        }

        [Fact]
        public async Task Service_CreateNoteAfterCheckPatientId_PatientNotFound()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 99,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            ServiceResult<NoteDto> result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Patient introuvable.", result.Errors![0].Message);
        }

        [Fact]
        public async Task Service_CreateNoteAfterCheckPatientId_InvalidModel()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = ""
            };

            // ACT
            ServiceResult<NoteDto> result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Commentary", result.Errors![0].Field);
            Assert.Equal("La note est obligatoire.", result.Errors[0].Message);
        }

        [Fact]
        public async Task Service_CreateNoteAfterCheckPatientId_PatientIdNull()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = null,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            ServiceResult<NoteDto> result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("PatientId", result.Errors![0].Field);
            Assert.Equal("L'identifiant du patient est obligatoire.", result.Errors[0].Message);
        }
    }
}
