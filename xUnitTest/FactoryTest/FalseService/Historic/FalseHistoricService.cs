using System.Net;

namespace FactoryTest.FalseService.Historic
{
    public class FalseHistoricService : HttpMessageHandler
    {
        private readonly List<HttpResponseMessage> _responseList = FalseResponseHistoric.CreateResponseList();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            if (requete.Headers.Authorization == null)
            {
                return _responseList[7];
            }

            string path = requete.RequestUri!.AbsolutePath;

            string body = string.Empty;
            if (requete.Content != null)
            {
                body = await requete.Content.ReadAsStringAsync(cancellationToken);
            }

            if (requete.Method == HttpMethod.Get && path.StartsWith("/Historic/GetNotesByPatientId/"))
            {
                if (path != "/Historic/GetNotesByPatientId/3")
                {
                    return _responseList[3];
                }
                return _responseList[0];
            }
            else if (requete.Method == HttpMethod.Post && path.StartsWith("/Historic/Create"))
            {
                if (body.Contains("\"commentary\":\"\""))
                {
                    return _responseList[4];
                }
                return _responseList[1];
            }
            else if (requete.Method == HttpMethod.Put && path.StartsWith("/Historic/Update/"))
            {
                string noteId = path.Replace("/Historic/Update/", "");

                if (body.Contains("\"commentary\":\"\""))
                {
                    return _responseList[4];
                }
                if (noteId.Length != 24)
                {
                    return _responseList[5];
                }
                if (noteId != "6759a1f2c3d4e5f601234567")
                {
                    return _responseList[6];
                }
                return _responseList[2];
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}