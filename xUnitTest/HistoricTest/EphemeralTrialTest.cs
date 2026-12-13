using EphemeralMongo;
using Historic.Database.Context;
using Historic.Database.Entity;
using Historic.Database.Repository;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace HistoricTest.Unitaire
{
    public class EphemeralTrialTest
    {
        [Fact]
        public async Task Ephemeral_NoteRepository_AllOperations()
        {
            // ARRANGE
            using IMongoRunner runner = await MongoRunner.RunAsync();

            DbContextOptions<DatabaseContext> options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseMongoDB(runner.ConnectionString, "HistoricTest")
                .Options;

            DatabaseContext writeContext = new DatabaseContext(options);
            NoteRepository writeRepository = new NoteRepository(writeContext);

            Note firstNote = new Note
            {
                PatientId = 1,
                CreationDate = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc),
                Commentary = "Le patient déclare se sentir fatigué en fin de journée."
            };
            Note secondNote = new Note
            {
                PatientId = 1,
                CreationDate = new DateTime(2026, 4, 2, 14, 30, 0, DateTimeKind.Utc),
                Commentary = "Poids stable depuis la dernière visite."
            };
            Note otherPatientNote = new Note
            {
                PatientId = 2,
                CreationDate = new DateTime(2026, 4, 5, 11, 0, 0, DateTimeKind.Utc),
                Commentary = "Aucune remarque particulière."
            };

            // ACT : Add
            await writeRepository.AddNote(firstNote);
            await writeRepository.AddNote(secondNote);
            await writeRepository.AddNote(otherPatientNote);

            DatabaseContext readContext = new DatabaseContext(options);
            NoteRepository readRepository = new NoteRepository(readContext);

            IEnumerable<Note> patientNotes = await readRepository.GetAllNotesByPatientId(1);
            Note? foundNote = await readRepository.GetNoteById(firstNote.Id);

            // ACT : Update
            firstNote.Commentary = "Fatigue confirmée, bilan sanguin prescrit.";
            await writeRepository.UpdateNote(firstNote);

            DatabaseContext checkContext = new DatabaseContext(options);
            NoteRepository checkRepository = new NoteRepository(checkContext);
            Note? updatedNote = await checkRepository.GetNoteById(firstNote.Id);

            // ASSERT
            Assert.NotEqual(ObjectId.Empty, firstNote.Id);
            Assert.NotEqual(firstNote.Id, secondNote.Id);
            Assert.Equal(2, patientNotes.Count());
            Assert.NotNull(foundNote);
            Assert.Equal("Le patient déclare se sentir fatigué en fin de journée.", foundNote?.Commentary);
            Assert.Equal("Fatigue confirmée, bilan sanguin prescrit.", updatedNote?.Commentary);
        }
    }
}