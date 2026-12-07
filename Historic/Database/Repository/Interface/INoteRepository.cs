using Historic.Database.Entity;
using MongoDB.Bson;

namespace Historic.Database.Repository.Interface
{
    public interface INoteRepository
    {
        public Task<IEnumerable<Note>> GetAllNotesByPatientId(int patientId);
        public Task<Note?> GetNoteById(ObjectId NoteId);
        public Task AddNote(Note note);
        public Task UpdateNote(Note note);
    }
}
