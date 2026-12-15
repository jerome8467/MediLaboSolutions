using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Result;

namespace Factory.Engine.Service.Interface
{
    public interface IHistoricOrchestratorService
    {
        Task<ServiceResult<NoteDto>> CreateNoteAfterCheckPatientId(NoteModel model, string token);
    }
}
