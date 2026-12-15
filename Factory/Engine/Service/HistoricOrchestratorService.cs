using Factory.Engine.Dto.Historic;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;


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

        public async Task<ServiceResult<NoteDto>> CreateNoteAfterCheckPatientId(NoteModel model, string token)
        {
            if (model.PatientId != null)
            {
                ServiceResult<PatientDto> resultPatient = await _patientService.GetPatientById(model.PatientId.Value, token);
                if (resultPatient.Errors != null)
                {
                    ServiceResult<NoteDto> result = new ServiceResult<NoteDto>();
                    result.StatusCode = resultPatient.StatusCode;
                    result.Errors = resultPatient.Errors;
                    return result;
                }
            }

            return await _historicService.AddNote(model, token);

        }
    }
}
