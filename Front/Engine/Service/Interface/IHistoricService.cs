using Front.Engine.Dto.Error;
using Front.Engine.Dto.Historic;
using Front.Engine.Service.Result;
using Front.Models.Historic;

namespace Front.Engine.Service.Interface
{
    public interface IHistoricService
    {
        Task<ServiceResult<NoteDto, List<ErrorDto>>> AddNote(NoteViewModel note, string token);
        Task<ServiceResult<NoteDto, List<ErrorDto>>> UpdateNote(NoteViewModel note, string noteId, string token);
    }
}