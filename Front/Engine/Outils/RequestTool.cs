using Front.Engine.Dto.Error;
using Front.Ressource;
using System.Net;

namespace Front.Engine.Outils
{
    public static class RequestTool
    {
        // Sends the request to the Gateway.
        // If the Gateway or Factory cannot be reached, returns a 503 response
        // in the same format as Factory errors (List<ErrorDto>).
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