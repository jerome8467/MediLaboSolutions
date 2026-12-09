using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;


namespace Factory.Engine.Service
{
    public class HistoricOrchestratorService : IHistoricOrchestratorService
    {
        private readonly IHistoricService _historicService;
        private readonly IPatientService _patientService;


        public HistoricOrchestratorService(IHistoricService historicService, IPatientService patientService)
        {
            _historicService = historicService;
            _patientService = patientService;
        }

        public async Task<HttpResponseMessage> CreateNoteAfterCheckPatientId(NoteModel model, string token)
        {
            if (model.PatientId != null)
            {
                HttpResponseMessage responsePatient = await _patientService.GetPatientById(model.PatientId.Value, token);
                if (!responsePatient.IsSuccessStatusCode)
                {
                    return responsePatient;
                }
            }

            HttpResponseMessage reponse = await _historicService.AddNote(model, token);
            return reponse;

        }
    }
}
