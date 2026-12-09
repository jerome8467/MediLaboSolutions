using Factory.Engine.Models;
using Factory.Engine.Service.Interface;
using Factory.Logger;

namespace Factory.Engine.Service
{
    public class DiabetesAlgorithmService : IDiabetesAlgorithmService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;

        public DiabetesAlgorithmService(HttpClient httpClient, IOutgoingCallLogger logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<HttpResponseMessage> DiabeteResultRequest(ExamRequestModel examRequest, string token)
        {
            string url = "Diabete/RequestExamen";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(examRequest);

            HttpResponseMessage reponse = await _httpClient.SendAsync(requete);

            await _logger.LogCall("DiabetesAlgorithm", url, reponse);

            return reponse;

        }

    }
}
