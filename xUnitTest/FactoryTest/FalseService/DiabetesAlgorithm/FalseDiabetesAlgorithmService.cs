using System.Net;

namespace FactoryTest.FalseService.DiabetesAlgorithm
{
    public class FalseDiabetesAlgorithmService : HttpMessageHandler
    {
        private readonly List<HttpResponseMessage> _responseList = FalseResponseDiabeteAlgorithm.CreateResponseList();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            if (requete.Headers.Authorization == null)
            {
                return _responseList[3];
            }

            string path = requete.RequestUri!.AbsolutePath;

            string body = string.Empty;
            if (requete.Content != null)
            {
                body = await requete.Content.ReadAsStringAsync(cancellationToken);
            }

            if (requete.Method == HttpMethod.Post && path.StartsWith("/Diabete/RequestExamen"))
            {
                if (!body.Contains("\"gender\":0") && !body.Contains("\"gender\":1"))
                {
                    return _responseList[2];
                }
                if (body.Contains("\"commentaryList\":[]"))
                {
                    return _responseList[0];
                }
                return _responseList[1];
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}