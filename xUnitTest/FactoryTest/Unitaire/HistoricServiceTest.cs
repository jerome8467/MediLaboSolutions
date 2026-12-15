using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using FactoryTest.FalseService.Historic;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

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

            _historicService = new HistoricService(httpClient, logger, new ErrorService(), NullLogger<HistoricService>.Instance);
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId()
        {
            // ACT
            ServiceResult<List<NoteDto>> result = await _historicService.GetAllNotesByPatientId(3, _token);

            // ASSERT
            List<NoteDto>? notes = result.Data;
            foreach (NoteDto note in notes!)
            {
                _output.WriteLine($"{note.Id} - {note.PatientId} - {note.CreationDate} - {note.Commentary}");
            }
            Assert.Null(result.Errors);
            Assert.Equal(2, notes.Count);
            Assert.Contains(notes, n => n.Commentary == "Bilan sanguin : cholestérol légèrement élevé.");
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId_NoNote()
        {
            // ACT
            ServiceResult<List<NoteDto>> result = await _historicService.GetAllNotesByPatientId(99, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Count} note(s)");
            Assert.Null(result.Errors);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data!);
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
            ServiceResult<NoteDto> result = await _historicService.AddNote(model, _token);

            // ASSERT
            NoteDto? note = result.Data;
            _output.WriteLine($"{note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Null(result.Errors);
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
            ServiceResult<NoteDto> result = await _historicService.AddNote(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Commentary", result.Errors![0].Field);
            Assert.Equal("La note est obligatoire.", result.Errors[0].Message);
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
            ServiceResult<NoteDto> result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f601234567", _token);

            // ASSERT
            NoteDto? note = result.Data;
            _output.WriteLine($"{note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Null(result.Errors);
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
            ServiceResult<NoteDto> result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f601234567", _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Commentary", result.Errors![0].Field);
            Assert.Equal("La note est obligatoire.", result.Errors[0].Message);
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
            ServiceResult<NoteDto> result = await _historicService.UpdateNote(model, "abc", _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Null(result.Errors![0].Field);
            Assert.Equal("L'identifiant de la note est invalide.", result.Errors[0].Message);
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
            ServiceResult<NoteDto> result = await _historicService.UpdateNote(model, "6759a1f2c3d4e5f6012345ff", _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(404, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Note introuvable.", result.Errors![0].Message);
        }
    }
}
