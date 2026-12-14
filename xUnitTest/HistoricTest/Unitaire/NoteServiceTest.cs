using EphemeralMongo;
using Historic.Database.Context;
using Historic.Database.Entity;
using Historic.Database.Repository;
using Historic.Database.Repository.Interface;
using Historic.Engine.Dto;
using Historic.Engine.Models;
using Historic.Engine.Service;
using Historic.Engine.Service.Interface;
using Historic.Engine.Service.Result;
using Historic.Ressource;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace HistoricTest.Unitaire
{
    public class NoteServiceTest : IDisposable
    {
        private readonly IMongoRunner _runner;
        private readonly DatabaseContext _dbContext;
        private readonly INoteRepository _noteRepository;
        private readonly INoteService _noteService;
        private readonly ITestOutputHelper _output;
        private readonly List<string> _listIds = new List<string>();

        public NoteServiceTest(ITestOutputHelper output)
        {
            _output = output;

            _runner = MongoRunner.Run();
            List<Note> listNotes = new List<Note>();

            DbContextOptions<DatabaseContext> options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseMongoDB(_runner.ConnectionString, "HistoricTest")
                .Options;
            _dbContext = new DatabaseContext(options);

            listNotes.Add(new Note
            {
                PatientId = 1,
                CreationDate = new DateTime(2024, 6, 18, 0, 0, 0, DateTimeKind.Utc),
                Commentary = "Bilan sanguin : cholestérol légèrement élevé."
            });
            listNotes.Add(new Note
            {
                PatientId = 1,
                CreationDate = new DateTime(2025, 11, 5, 0, 0, 0, DateTimeKind.Utc),
                Commentary = "La patiente signale des vertiges en se levant le matin."
            });
            listNotes.Add(new Note
            {
                PatientId = 2,
                CreationDate = new DateTime(2024, 9, 2, 0, 0, 0, DateTimeKind.Utc),
                Commentary = "Consultation de routine. Tension normale."
            });

            foreach (Note note in listNotes)
            {
                _dbContext.Notes.Add(note);
                _dbContext.SaveChanges();
                _listIds.Add(note.Id.ToString());
            }

            _noteRepository = new NoteRepository(_dbContext);
            _noteService = new NoteService(_noteRepository);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
            _runner.Dispose();
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId()
        {
            // ACT
            ServiceResult<IEnumerable<NoteDto>> result = await _noteService.GetAllNotesByPatientId(1);

            // ASSERT
            foreach (NoteDto note in result.Data!)
            {
                _output.WriteLine($"{note.Id} - {note.PatientId} - {note.CreationDate} - {note.Commentary}");
            }
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data!.Count());
            Assert.Contains(result.Data!, n => n.Commentary == "Bilan sanguin : cholestérol légèrement élevé.");
        }

        [Fact]
        public async Task Service_GetAllNotesByPatientId_NoNote()
        {
            // ACT
            ServiceResult<IEnumerable<NoteDto>> result = await _noteService.GetAllNotesByPatientId(99);

            // ASSERT
            _output.WriteLine($"{result.Data?.Count()} note(s)");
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
            ServiceResult<NoteDto> result = await _noteService.AddNote(model);
            ServiceResult<IEnumerable<NoteDto>> patientNotes = await _noteService.GetAllNotesByPatientId(3);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.PatientId} - {result.Data?.CreationDate} - {result.Data?.ModificationDate} - {result.Data?.Commentary}");
            Assert.Empty(result.Errors);
            Assert.NotNull(result.Data);
            Assert.False(string.IsNullOrEmpty(result.Data?.Id));
            Assert.Equal(3, result.Data?.PatientId);
            Assert.Single(patientNotes.Data!);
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
            ServiceResult<NoteDto> result = await _noteService.AddNote(model);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.NotEmpty(result.Errors);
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
            ServiceResult<NoteDto> result = await _noteService.UpdateNote(model, _listIds.First());

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.PatientId} - {result.Data?.CreationDate} - {result.Data?.ModificationDate} - {result.Data?.Commentary}");
            Assert.Empty(result.Errors);
            Assert.Equal("Cholestérol élevé confirmé, régime alimentaire prescrit.", result.Data?.Commentary);
            Assert.NotNull(result.Data?.ModificationDate);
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
            ServiceResult<NoteDto> result = await _noteService.UpdateNote(model, _listIds.First());

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.NotEmpty(result.Errors);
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
            ServiceResult<NoteDto> result = await _noteService.UpdateNote(model, "abc");

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.Equal(NoteRessource.NoteIdInvalid, result.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task Service_UpdateNote_NotFound()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };
            string unknownId = ObjectId.GenerateNewId().ToString();

            // ACT
            ServiceResult<NoteDto> result = await _noteService.UpdateNote(model, unknownId);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.Equal(NoteRessource.NoteNotFound, result.Errors[0].ErrorMessage);
        }
    }
}