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

        /// <summary>
        /// Builds the file of a patient according to the role. The patient is required: without it, the errors are returned.
        /// For the Praticien, adds the notes then the diabetes risk. If Historic or DiabetesAlgorithm fails,
        /// the file is still returned, with the unavailable part marked by an error message.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        /// <param name="role">The role of the connected user (Organisateur or Praticien).</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>A PatientDto for the Organisateur, a PatientForPraticienDto for the Praticien, or the errors and their status code.</returns>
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
                    Street = patientDto.Street,
                    PostalCode = patientDto.PostalCode,
                    City = patientDto.City,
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
