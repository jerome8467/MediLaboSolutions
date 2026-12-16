using Factory.Ressource;
using System.Net;

namespace Factory.Engine.Outils
{
    public static class RequestTool
    {
        public static async Task<HttpResponseMessage> SendRequest(HttpClient httpClient, HttpRequestMessage requete, string microservice, ILogger logger)
        {
            try
            {
                return await httpClient.SendAsync(requete);
            }
            catch (Exception exception) when (exception is HttpRequestException || exception is TaskCanceledException)
            {
                string message = FactoryRessource.UnexpectedError;

                if (microservice == "Patients")
                    message = FactoryRessource.PatientsUnavailable;
                else if (microservice == "Historic")
                    message = FactoryRessource.HistoricUnavailable;
                else if (microservice == "DiabetesAlgorithm")
                    message = FactoryRessource.DiabeteUnavailable;

                // Details in the log, simple message for the Front
                logger.LogError(exception, message);

                // Same format as a 404 of the microservices : { "message": "..." }
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = JsonContent.Create(new { message = message })
                };
            }
        }
    }
}