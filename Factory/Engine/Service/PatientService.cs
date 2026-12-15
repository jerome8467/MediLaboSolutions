using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Patient;
using Factory.Engine.Models.Patient;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using Factory.Ressource;

namespace Factory.Engine.Service
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;
        private readonly IErrorService _errorService;
        private readonly ILogger<PatientService> _applicationLogger;

        public PatientService(HttpClient httpClient, IOutgoingCallLogger logger, IErrorService errorService, ILogger<PatientService> applicationLogger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _errorService = errorService;
            _applicationLogger = applicationLogger;
        }

        public async Task<ServiceResult<PatientsListDto>> GetAllPatients(PatientsFiltreModel filtre, string token)
        {
            ServiceResult<PatientsListDto> result = new ServiceResult<PatientsListDto>();

            List<string> parametres = new List<string>();

            if (filtre.Page != null)
                parametres.Add("Page=" + filtre.Page.Value);

            if (filtre.PageSize != null)
                parametres.Add("PageSize=" + filtre.PageSize.Value);

            if (filtre.FirstName != null)
                parametres.Add("FirstName=" + Uri.EscapeDataString(filtre.FirstName));

            if (filtre.LastName != null)
                parametres.Add("LastName=" + Uri.EscapeDataString(filtre.LastName));

            if (filtre.Birthday != null)
                parametres.Add("Birthday=" + filtre.Birthday.Value.ToString("yyyy-MM-dd"));

            if (filtre.Gender != null)
                parametres.Add("Gender=" + (int)filtre.Gender.Value);

            if (filtre.Address != null)
                parametres.Add("Address=" + Uri.EscapeDataString(filtre.Address));

            if (filtre.PhoneNumber != null)
                parametres.Add("PhoneNumber=" + Uri.EscapeDataString(filtre.PhoneNumber));

            string url = "Patients/GetByList";

            if (parametres.Count > 0)
                url = url + "?" + string.Join("&", parametres);

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, url);
            requete.Headers.Add("Authorization", token);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            PatientsListDto? patientsList = await reponse.Content.ReadFromJsonAsync<PatientsListDto>();
            if (patientsList == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponsePatient);
                return result;
            }

            // INITIALS AND AGE
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            foreach (PatientsListDto.PatientItem patient in patientsList.Patients)
            {
                MappingInitialsAndAge(patient, today);
            }

            result.Data = patientsList;
            return result;
        }

        public async Task<ServiceResult<PatientDto>> GetPatientById(int id, string token)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            string url = "Patients/GetById/" + id;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, url);
            requete.Headers.Add("Authorization", token);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            PatientDto? patientDto = await reponse.Content.ReadFromJsonAsync<PatientDto>();
            if (patientDto == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponsePatient);
                return result;
            }

            result.Data = patientDto;
            return result;
        }

        public async Task<ServiceResult<PatientDto>> AddPatient(PatientModel patientModel, string token)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            string url = "Patients/Create";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(patientModel);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            PatientDto? patientDto = await reponse.Content.ReadFromJsonAsync<PatientDto>();
            if (patientDto == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponsePatient);
                return result;
            }

            result.Data = patientDto;
            return result;
        }

        public async Task<ServiceResult<PatientDto>> UpdatePatient(PatientModel patientModel, int id, string token)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            string url = "Patients/Update/" + id;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(patientModel);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            PatientDto? patientDto = await reponse.Content.ReadFromJsonAsync<PatientDto>();
            if (patientDto == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponsePatient);
                return result;
            }

            result.Data = patientDto;
            return result;
        }


        ///////////////////// PRIVATE FONCTION /////////////////////

        private void MappingInitialsAndAge(PatientsListDto.PatientItem patient, DateOnly today)
        {
            if (patient.FirstName.Length > 0 && patient.LastName.Length > 0)
                patient.Initials = patient.FirstName.Substring(0, 1) + patient.LastName.Substring(0, 1);

            // Age : one year less if the birthday has not yet passed this year
            patient.Age = today.Year - patient.Birthday.Year;
            if (patient.Birthday > today.AddYears(-patient.Age))
                patient.Age = patient.Age - 1;
        }

        
    }
}
