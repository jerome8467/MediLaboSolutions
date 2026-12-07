using Factory.Engine.Models.Patient;
using Factory.Engine.Service.Interface;
using Factory.Logger;

namespace Factory.Engine.Service
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;

        public PatientService(HttpClient httpClient, IOutgoingCallLogger logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<HttpResponseMessage> GetAllPatients(PatientsFiltreModel filtre, string token)
        {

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

            return reponse;
        }

        public async Task<HttpResponseMessage> GetPatientById(int id, string token)
        {

            string url = "Patients/GetById/" + id;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, url);
            requete.Headers.Add("Authorization", token);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            return reponse;
        }

        public async Task<HttpResponseMessage> AddPatient(PatientModel patientModel, string token)
        {
            string url = "Patients/Create";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(patientModel);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            return reponse;
        }

        public async Task<HttpResponseMessage> UpdatePatient(PatientModel patientModel, int id, string token)
        {
            string url = "Patients/Update/" + id;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(patientModel);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Patients", url, reponse);

            return reponse;

        }

    }
}