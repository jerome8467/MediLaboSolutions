using Factory.Engine.Models.Historic;

namespace Factory.Engine.Service.Interface
{
    public interface IHistoricService
    {
        Task<HttpResponseMessage> GetAllNotesByPatientId(int patientId, string token);
        Task<HttpResponseMessage> AddNote(NoteModel model, string token);
        Task<HttpResponseMessage> UpdateNote(NoteModelForUpdate model, string noteId, string token);

    }
}
