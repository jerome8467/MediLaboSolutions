using Factory.Ressource;
using System.Net;

namespace Factory.Engine.Outils
{
    public static class RequestTool
    {

        /// <summary>
        /// Sends the request to a microservice. If the microservice cannot be reached,
        /// logs the exception and returns a 503 response with the message of this microservice, in the same format as a 404: { "message": "..." }.
        /// </summary>
        /// <param name="httpClient">The HttpClient of the calling service.</param>
        /// <param name="requete">The request to send.</param>
        /// <param name="microservice">The name of the microservice (Patients, Historic or DiabetesAlgorithm), used to choose the message.</param>
        /// <param name="logger">The logger of the calling service.</param>
        /// <returns>The response of the microservice, or the 503 response.</returns>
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