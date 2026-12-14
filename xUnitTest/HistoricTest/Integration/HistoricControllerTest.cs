using EphemeralMongo;
using Historic.Database.Context;
using Historic.Database.Entity;
using Historic.Engine.Dto;
using Historic.Engine.Models;
using HistoricTest.Integration.Outils;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using System.Net;
using System.Net.Http.Json;

namespace HistoricTest.Integration
{
    public class HistoricControllerTest : IDisposable
    {
        private readonly IMongoRunner _runner;
        private readonly DatabaseContext _dbContext;
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public HistoricControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _runner = MongoRunner.Run();

            DbContextOptions<DatabaseContext> options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseMongoDB(_runner.ConnectionString, "HistoricTest")
                .Options;
            _dbContext = new DatabaseContext(options);

            _factory = new CustomWebApplicationFactory(_runner);
        }

        public void Dispose()
        {
            _factory.Dispose();
            _dbContext.Dispose();
            _runner.Dispose();
        }

        [Fact]
        public async Task Controller_GetNotesByPatientId_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Historic/GetNotesByPatientId/1", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetNotesByPatientId_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Historic/GetNotesByPatientId/1", TestContext.Current.CancellationToken);
            List<NoteDto>? notes = await response.Content.ReadFromJsonAsync<List<NoteDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            foreach (NoteDto note in notes!)
            {
                _output.WriteLine($"{(int)response.StatusCode} - {note.Id} - {note.PatientId} - {note.CreationDate} - {note.Commentary}");
            }
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(notes);
            Assert.Equal(3, notes?.Count);
        }

        [Fact]
        public async Task Controller_AddNote_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            NoteModel noteModel = CreateModel.NewValidNoteModel("Le patient déclare dormir mal depuis un mois.");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", noteModel, TestContext.Current.CancellationToken);
            int noteCount = await _dbContext.Notes.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {noteCount} note(s)");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal(54, noteCount);
        }

        [Fact]
        public async Task Controller_AddNote_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModel noteModel = CreateModel.NewValidNoteModel("Le patient déclare dormir mal depuis un mois.");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", noteModel, TestContext.Current.CancellationToken);
            NoteDto? note = await response.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);
            int noteCount = await _dbContext.Notes.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary} - {noteCount} note(s)");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(note);
            Assert.Equal("Le patient déclare dormir mal depuis un mois.", note?.Commentary);
            Assert.Equal(55, noteCount);
        }

        [Fact]
        public async Task Controller_AddNote_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModel noteModel = CreateModel.NewValidNoteModel("");

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", noteModel, TestContext.Current.CancellationToken);
            int noteCount = await _dbContext.Notes.CountAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {noteCount} note(s)");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(54, noteCount);
        }

        [Fact]
        public async Task Controller_UpdateNote_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            Note note = await _dbContext.Notes
                .AsNoTracking()
                .FirstAsync(n => n.PatientId == 1, TestContext.Current.CancellationToken);
            NoteModelForUpdate noteModel = CreateModel.NewValidNoteModelForUpdate("Vertiges confirmés, examen complémentaire prescrit.");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync($"/Historic/Update/{note.Id}", noteModel, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_UpdateNote_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            Note note = await _dbContext.Notes
                .AsNoTracking()
                .FirstAsync(n => n.PatientId == 1, TestContext.Current.CancellationToken);
            NoteModelForUpdate noteModel = CreateModel.NewValidNoteModelForUpdate("Vertiges confirmés, examen complémentaire prescrit.");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync($"/Historic/Update/{note.Id}", noteModel, TestContext.Current.CancellationToken);
            Note updatedNote = await _dbContext.Notes
                .AsNoTracking()
                .FirstAsync(n => n.Id == note.Id, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {updatedNote.Id} - {updatedNote.Commentary} - {updatedNote.ModificationDate}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Vertiges confirmés, examen complémentaire prescrit.", updatedNote.Commentary);
            Assert.NotNull(updatedNote.ModificationDate);
        }

        [Fact]
        public async Task Controller_UpdateNote_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            Note note = await _dbContext.Notes
                .AsNoTracking()
                .FirstAsync(n => n.PatientId == 1, TestContext.Current.CancellationToken);
            NoteModelForUpdate noteModel = CreateModel.NewValidNoteModelForUpdate("");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync($"/Historic/Update/{note.Id}", noteModel, TestContext.Current.CancellationToken);
            Note unchangedNote = await _dbContext.Notes
                .AsNoTracking()
                .FirstAsync(n => n.Id == note.Id, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {unchangedNote.Id} - {unchangedNote.Commentary} - {unchangedNote.ModificationDate}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(note.Commentary, unchangedNote.Commentary);
        }

        [Fact]
        public async Task Controller_UpdateNote_InvalidId()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModelForUpdate noteModel = CreateModel.NewValidNoteModelForUpdate("Vertiges confirmés, examen complémentaire prescrit.");

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Historic/Update/abc", noteModel, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Controller_UpdateNote_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModelForUpdate noteModel = CreateModel.NewValidNoteModelForUpdate("Vertiges confirmés, examen complémentaire prescrit.");
            string unknownId = ObjectId.GenerateNewId().ToString();

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync($"/Historic/Update/{unknownId}", noteModel, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Controller_GetNotesByPatientId_WrongRole()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");

            // ACT
            HttpResponseMessage response = await client.GetAsync("/Historic/GetNotesByPatientId/1", TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}