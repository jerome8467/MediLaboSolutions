using Factory.Engine.Dto;
using Factory.Engine.Models;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Ressource;
using static Factory.Engine.Dto.PatientForPraticienDto;

namespace Factory.Engine.Service
{
    public class PatientDetailsOrchestratorService : IPatientDetailsOrchestratorService
    {

        private readonly IPatientService _patientService;
        private readonly IHistoricService _historicService;
        private readonly IDiabetesAlgorithmService _diabeteService;
        private readonly ILogger<PatientDetailsOrchestratorService> _logger;

        public PatientDetailsOrchestratorService(IPatientService patientService, IHistoricService historicService, IDiabetesAlgorithmService diabeteService, ILogger<PatientDetailsOrchestratorService> logger)
        {
            _patientService = patientService;
            _historicService = historicService;
            _diabeteService = diabeteService;
            _logger = logger;
        }

        public async Task<ServiceResult<PatientDto>> GetPatientDetailsById(int id, string role, string token)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            // PATIENT
            HttpResponseMessage responsePatient = await _patientService.GetPatientById(id, token);
            if (!responsePatient.IsSuccessStatusCode)
            {
                result.StatusCode = (int)responsePatient.StatusCode;
                result.Error = await responsePatient.Content.ReadAsStringAsync();
                return result;
            }

            PatientDto? patientDto = await responsePatient.Content.ReadFromJsonAsync<PatientDto>();
            if (patientDto == null)
            {
                result.StatusCode = 500;
                result.Error = string.Empty;
                _logger.LogError(FactoryRessource.InvalidResponsePatient);
                return result;   
            }

            if (role == "Praticien")
            {

                // HISTORIC
                HttpResponseMessage reponseHistoric = await _historicService.GetAllNotesByPatientId(id, token);
                if (!reponseHistoric.IsSuccessStatusCode)
                {
                    result.StatusCode = (int)reponseHistoric.StatusCode;
                    result.Error = await reponseHistoric.Content.ReadAsStringAsync();
                    return result;
                }

                List<NoteDto>? historics = await reponseHistoric.Content.ReadFromJsonAsync<List<NoteDto>>();

                List<string> commentarys = new List<string>();

                if(historics != null)
                {
                    foreach (NoteDto note in historics)
                    {
                        commentarys.Add(note.Commentary);
                    }
                }

                // DIABETE
                ExamRequestModel examRequest = new ExamRequestModel
                {
                    Birthday = patientDto.Birthday,
                    Gender = patientDto.Gender.GenderValue,
                    CommentaryList = commentarys
                };

                HttpResponseMessage reponseDiabete = await _diabeteService.DiabeteResultRequest(examRequest, token);
                if (!reponseDiabete.IsSuccessStatusCode)
                {
                    result.StatusCode = (int)reponseDiabete.StatusCode;
                    result.Error = await reponseDiabete.Content.ReadAsStringAsync();
                    return result;
                }

                ExamResultDto? resultDto = await reponseDiabete.Content.ReadFromJsonAsync<ExamResultDto>();
                if (resultDto == null)
                {
                    result.StatusCode = 500;
                    result.Error = string.Empty;
                    _logger.LogError(FactoryRessource.InvalidResponseDiabete);
                    return result;
                }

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
