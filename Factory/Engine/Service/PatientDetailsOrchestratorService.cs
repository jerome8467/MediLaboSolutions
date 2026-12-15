using Factory.Engine.Dto.DiabetesAlgorithm;
using Factory.Engine.Dto.Historic;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Models;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using static Factory.Engine.Dto.Patient.PatientForPraticienDto;

namespace Factory.Engine.Service
{
    public class PatientDetailsOrchestratorService : IPatientDetailsOrchestratorService
    {

        private readonly IPatientService _patientService;
        private readonly IHistoricService _historicService;
        private readonly IDiabetesAlgorithmService _diabeteService;

        public PatientDetailsOrchestratorService(IPatientService patientService, IHistoricService historicService, IDiabetesAlgorithmService diabeteService)
        {
            _patientService = patientService;
            _historicService = historicService;
            _diabeteService = diabeteService;
        }

        public async Task<ServiceResult<PatientDto>> GetPatientDetailsById(int id, string role, string token)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            // PATIENT
            ServiceResult<PatientDto> resultPatient = await _patientService.GetPatientById(id, token);
            if (resultPatient.Errors != null)
            {
                result.StatusCode = resultPatient.StatusCode;
                result.Errors = resultPatient.Errors;
                return result;
            }

            PatientDto patientDto = resultPatient.Data!;

            if (role == "Praticien")
            {

                // HISTORIC
                ServiceResult<List<NoteDto>> resultHistoric = await _historicService.GetAllNotesByPatientId(id, token);
                if (resultHistoric.Errors != null)
                {
                    result.StatusCode = resultHistoric.StatusCode;
                    result.Errors = resultHistoric.Errors;
                    return result;
                }

                List<NoteDto> historics = resultHistoric.Data!;

                List<string> commentarys = new List<string>();
                foreach (NoteDto note in historics)
                {
                    commentarys.Add(note.Commentary);
                }

                // DIABETE
                ExamRequestModel examRequest = new ExamRequestModel
                {
                    Birthday = patientDto.Birthday,
                    Gender = patientDto.Gender.GenderValue,
                    CommentaryList = commentarys
                };

                ServiceResult<ExamResultDto> resultDiabete = await _diabeteService.DiabeteResultRequest(examRequest, token);
                if (resultDiabete.Errors != null)
                {
                    result.StatusCode = resultDiabete.StatusCode;
                    result.Errors = resultDiabete.Errors;
                    return result;
                }

                ExamResultDto resultDto = resultDiabete.Data!;

                // RESULT
                PatientForPraticienDto patientForPraticienDto = new PatientForPraticienDto
                {
                    Id = patientDto.Id,
                    FirstName = patientDto.FirstName,
                    LastName = patientDto.LastName,
                    Birthday = patientDto.Birthday,
                    Gender = patientDto.Gender,
                    Address = patientDto.Address,
                    PhoneNumber = patientDto.PhoneNumber,

                    Historics = historics,
                    DiabeteResult = new DiabeteDetails
                    {
                        DangerLevelValue = resultDto.DangerLevelValue,
                        DangerLevelTitle = resultDto.DangerLevelTitle
                    }
                };
                result.Data = patientForPraticienDto;
                return result;
            }

            else
            {
                result.Data = patientDto;
                return result;
            }

        }

    }
}
