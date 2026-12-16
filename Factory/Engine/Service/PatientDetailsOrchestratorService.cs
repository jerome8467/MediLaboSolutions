using Factory.Engine.Dto.DiabetesAlgorithm;
using Factory.Engine.Dto.Historic;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Models;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Ressource;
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
                PatientForPraticienDto patientForPraticienDto = new PatientForPraticienDto
                {
                    Id = patientDto.Id,
                    FirstName = patientDto.FirstName,
                    LastName = patientDto.LastName,
                    Birthday = patientDto.Birthday,
                    Gender = patientDto.Gender,
                    Address = patientDto.Address,
                    PhoneNumber = patientDto.PhoneNumber
                };
                result.Data = patientForPraticienDto;

                // HISTORIC : optional, the risk depends on it
                ServiceResult<List<NoteDto>> resultHistoric = await _historicService.GetAllNotesByPatientId(id, token);
                if (resultHistoric.Errors != null)
                {
                    patientForPraticienDto.HistoricsError = FactoryRessource.HistoricUnavailable;
                    patientForPraticienDto.DiabeteResultError = FactoryRessource.RiskNotCalculated;
                    return result;
                }

                patientForPraticienDto.Historics = resultHistoric.Data!;

                List<string> commentarys = new List<string>();
                foreach (NoteDto note in patientForPraticienDto.Historics)
                {
                    commentarys.Add(note.Commentary);
                }

                // DIABETE : optional
                ExamRequestModel examRequest = new ExamRequestModel
                {
                    Birthday = patientDto.Birthday,
                    Gender = patientDto.Gender.GenderValue,
                    CommentaryList = commentarys
                };

                ServiceResult<ExamResultDto> resultDiabete = await _diabeteService.DiabeteResultRequest(examRequest, token);
                if (resultDiabete.Errors != null)
                {
                    patientForPraticienDto.DiabeteResultError = FactoryRessource.DiabeteUnavailable;
                    return result;
                }

                patientForPraticienDto.DiabeteResult = new DiabeteDetails
                {
                    DangerLevelValue = resultDiabete.Data!.DangerLevelValue,
                    DangerLevelTitle = resultDiabete.Data.DangerLevelTitle
                };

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
