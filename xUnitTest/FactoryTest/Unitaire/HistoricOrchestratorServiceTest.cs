using Factory.Engine.Dto;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Logger;
using FactoryTest.FalseService.Historic;
using FactoryTest.FalseService.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;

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

            HttpClient historicClient = new HttpClient(new FalseHistoricService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            HttpClient patientsClient = new HttpClient(new FalsePatientsService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IHistoricService historicService = new HistoricService(historicClient, logger);
            IPatientService patientService = new PatientService(patientsClient, logger);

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
            HttpResponseMessage result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);
            NoteDto? note = await result.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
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
            HttpResponseMessage result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Contains("Patient introuvable.", content);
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
            HttpResponseMessage result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("La note est obligatoire.", content);
        }
    }
}
