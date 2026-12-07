using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;
using Factory.Logger;

namespace Factory.Engine.Service
{
    public class HistoricService : IHistoricService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;

        public HistoricService(HttpClient httpClient, IOutgoingCallLogger logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<HttpResponseMessage> GetAllNotesByPatientId(int patientId, string token)
        {
            string url = "Historic/GetNotesByPatientId/" + patientId;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, url);
            requete.Headers.Add("Authorization", token);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Historic", url, reponse);

            return reponse;
        }

        public async Task<HttpResponseMessage> AddNote(NoteModel model, string token)
        {
            string url = "Historic/Create";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(model);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Historic", url, reponse);

            return reponse;
        }

        public async Task<HttpResponseMessage> UpdateNote(NoteModelForUpdate model, string noteId, string token)
        {
            string url = "Historic/Update/" + noteId;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(model);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("Historic", url, reponse);

            return reponse;
        }

    }
}
