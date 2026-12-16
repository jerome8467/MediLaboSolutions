using Front.Engine.Dto.Error;
using Front.Engine.Dto.Patient;
using Front.Engine.Outils;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Patient;
using System.Net.Http.Headers;

namespace Front.Engine.Service
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PatientService> _logger;

        public PatientService(HttpClient httpClient, ILogger<PatientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ServiceResult<PatientsListDto, List<ErrorDto>>> GetAllPatients(PatientsFiltreViewModel filtre, string token)
        {
            ServiceResult<PatientsListDto, List<ErrorDto>> result = new ServiceResult<PatientsListDto, List<ErrorDto>>();


            List<string> parametres = new List<string>();
            parametres.Add("Page=" + filtre.Page);
            parametres.Add("PageSize=" + filtre.PageSize);

            if (filtre.LastName != null)
                parametres.Add("LastName=" + Uri.EscapeDataString(filtre.LastName));

            if (filtre.FirstName != null)
                parametres.Add("FirstName=" + Uri.EscapeDataString(filtre.FirstName));

            if (filtre.Birthday != null)
                parametres.Add("Birthday=" + filtre.Birthday.Value.ToString("yyyy-MM-dd"));

            if (filtre.Gender != null)
                parametres.Add("Gender=" + (int)filtre.Gender.Value);

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, "Patients/GetByList?" + string.Join("&", parametres));
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);


            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<PatientsListDto>();

            return result;
        }

        public async Task<ServiceResult<PatientDto, List<ErrorDto>>> AddPatient(PatientViewModel patient, string token)
        {
            ServiceResult<PatientDto, List<ErrorDto>> result = new ServiceResult<PatientDto, List<ErrorDto>>();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, "Patients/Create");
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            requete.Content = JsonContent.Create(patient);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<PatientDto>();

            return result;
        }

        public async Task<ServiceResult<PatientDto, List<ErrorDto>>> UpdatePatient(PatientViewModel patient, int id, string token)
        {
            ServiceResult<PatientDto, List<ErrorDto>> result = new ServiceResult<PatientDto, List<ErrorDto>>();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, "Patients/Update/" + id);
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            requete.Content = JsonContent.Create(patient);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<PatientDto>();

            return result;
        }

        public async Task<ServiceResult<PatientForPraticienDto, List<ErrorDto>>> GetPatientDetails(int id, string token)
        {
            ServiceResult<PatientForPraticienDto, List<ErrorDto>> result = new ServiceResult<PatientForPraticienDto, List<ErrorDto>>();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, "PatientDetails/GetById/" + id);
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<PatientForPraticienDto>();

            return result;
        }
    }
}