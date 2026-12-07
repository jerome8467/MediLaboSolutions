using Historic.Engine.Dto;
using Historic.Engine.Models;
using Historic.Engine.Service.Result;

namespace Historic.Engine.Service.Interface
{
    public interface INoteService
    {
        public Task<ServiceResult<IEnumerable<NoteDto>>> GetAllNotesByPatientId(int patientId);
        public Task<ServiceResult<NoteDto>> AddNote(NoteModel model);
        public Task<ServiceResult<NoteDto>> UpdateNote(NoteModelForUpdate model, string id);
    }
}
