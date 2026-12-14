using Factory.Engine.Dto;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Logger;
using FactoryTest.FalseService.Historic;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Unitaire
{
    public class HistoricServiceTest
    {
        private readonly IHistoricService _historicService;
        private readonly string _token = "Bearer eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public HistoricServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalseHistoricService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());

            _historicService = new HistoricService(httpClient, logger);
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId()
        {
            // ACT
            HttpResponseMessage result = await _historicService.GetAllNotesByPatientId(3, _token);
            List<NoteDto>? notes = await result.Content.ReadFromJsonAsync<List<NoteDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            foreach (NoteDto note in notes!)
            {
                _output.WriteLine($"{(int)result.StatusCode} - {note.Id} - {note.PatientId} - {note.CreationDate} - {note.Commentary}");
            }
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Equal(2, notes.Count);
            Assert.Contains(notes, n => n.Commentary == "Bilan sanguin : cholestérol légèrement élevé.");
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId_NoNote()
        {
            // ACT
            HttpResponseMessage result = await _historicService.GetAllNotesByPatientId(99, _token);
            List<NoteDto>? notes = await result.Content.ReadFromJsonAsync<List<NoteDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {notes?.Count} note(s)");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(notes);
            Assert.Empty(notes!);
        }

        [Fact]
        public async Task Service_AddNote()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            HttpResponseMessage result = await _historicService.AddNote(model, _token);
            NoteDto? note = await result.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(note);
            Assert.False(string.IsNullOrEmpty(note!.Id));
            Assert.Equal(3, note.PatientId);
            Assert.Null(note.ModificationDate);
        }

        [Fact]
        public async Task Service_AddNote_InvalidModel()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = ""
            };

            // ACT
            HttpResponseMessage result = await _historicService.AddNote(model, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("La note est obligatoire.", content);
        }

        [Fact]
        public async Task Service_UpdateNote()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f601234567", _token);
            NoteDto? note = await result.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(note);
            Assert.Equal("Cholestérol élevé confirmé, régime alimentaire prescrit.", note!.Commentary);
            Assert.NotNull(note.ModificationDate);
        }

        [Fact]
        public async Task Service_UpdateNote_InvalidModel()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = ""
            };

            // ACT
            HttpResponseMessage result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f601234567", _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("La note est obligatoire.", content);
        }

        [Fact]
        public async Task Service_UpdateNote_InvalidId()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage result = await _historicService.UpdateNote(model, "abc", _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("L'identifiant de la note est invalide.", content);
        }

        [Fact]
        public async Task Service_UpdateNote_NotFound()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f6012345ff", _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Contains("Note introuvable.", content);
        }
    }
}