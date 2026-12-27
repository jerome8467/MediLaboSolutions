using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Historic;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Ressource;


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

        /// <summary>
        /// Checks that a patient id is provided and that the patient exists in Patients, then creates the note in Historic.
        /// </summary>
        /// <param name="model">The note sent by the Front (patient id + commentary).</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>The created note, or the errors and their status code.</returns>
        public async Task<ServiceResult<NoteDto>> CreateNoteAfterCheckPatientId(NoteModel model, string token)
        {
            ServiceResult<NoteDto> resultHistoric = new ServiceResult<NoteDto>();

            if (model.PatientId == null)
            {
                resultHistoric.StatusCode = 400;
                ErrorDto errorDto = new ErrorDto
                {
                    Field = "PatientId",
                    Message = FactoryRessource.PatientIdRequired,
                };
                resultHistoric.Errors = new List<ErrorDto> { errorDto };
                return resultHistoric;
            }
            else 
            {
                ServiceResult<PatientDto> resultPatient = await _patientService.GetPatientById(model.PatientId.Value, token);
                if (resultPatient.Errors != null)
                {
                    resultHistoric.StatusCode = resultPatient.StatusCode;
                    resultHistoric.Errors = resultPatient.Errors;
                    return resultHistoric;
                }
            }

            return await _historicService.AddNote(model, token);

        }
    }
}
