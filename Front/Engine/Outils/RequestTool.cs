using Front.Engine.Dto.Error;
using Front.Ressource;
using System.Net;

namespace Front.Engine.Outils
{
    public static class RequestTool
    {

        /// <summary>
        /// Sends the request to the Gateway. If the Gateway or Factory cannot be reached,
        /// returns a 503 response in the same format as Factory errors (List of ErrorDto).
        /// </summary>
        /// <param name="httpClient">The HttpClient of the calling service.</param>
        /// <param name="requete">The request to send.</param>
        /// <param name="logger">The logger of the calling service.</param>
        /// <returns>The response of the Gateway, or the 503 response.</returns>
        public static async Task<HttpResponseMessage> SendRequest(HttpClient httpClient, HttpRequestMessage requete, ILogger logger)
        {
            try
            {
                return await httpClient.SendAsync(requete);
            }
            catch (Exception exception) when (exception is HttpRequestException || exception is TaskCanceledException)
            {
                logger.LogError(exception, FrontRessource.ServerUnavailable);

                List<ErrorDto> errors = new List<ErrorDto>
                {
                    new ErrorDto { Field = null, Message = FrontRessource.ServerUnavailable }
                };

                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = JsonContent.Create(errors)
                };
            }
        }
    }
}