using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Result;

namespace Factory.Engine.Service.Interface
{
    public interface IHistoricService
    {
        Task<ServiceResult<List<NoteDto>>> GetAllNotesByPatientId(int patientId, string token);
        Task<ServiceResult<NoteDto>> AddNote(NoteModel model, string token);
        Task<ServiceResult<NoteDto>> UpdateNote(NoteModelForUpdate model, string noteId, string token);

    }
}
