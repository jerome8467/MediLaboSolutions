using Historic.Database.Context;
using Historic.Database.Entity;
using Historic.Database.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace Historic.Database.Repository
{
    public class NoteRepository : INoteRepository
    {

        private readonly DatabaseContext _dbContext;

        public NoteRepository(DatabaseContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Note>> GetAllNotesByPatientId(int patientId)
        {
            return await _dbContext.Notes.Where(n => n.PatientId == patientId).ToListAsync();
        }
        public async Task<Note?> GetNoteById(ObjectId NoteId)
        {
            Note? note =  await _dbContext.Notes.Where(n => n.Id == NoteId).FirstOrDefaultAsync();
            return note;
        }
        public async Task AddNote(Note note)
        {
            _dbContext.Notes.Add(note);
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateNote(Note note)
        {
            _dbContext.Notes.Update(note);
            await _dbContext.SaveChangesAsync();
        }
    }
}
