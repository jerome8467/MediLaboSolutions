using Factory.Engine.Models.Historic;

namespace Factory.Engine.Service.Interface
{
    public interface IHistoricOrchestratorService
    {
        Task<HttpResponseMessage> CreateNoteAfterCheckPatientId(NoteModel model, string token);
    }
}
