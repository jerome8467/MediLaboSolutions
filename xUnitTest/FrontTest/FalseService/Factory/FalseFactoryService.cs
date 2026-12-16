using System.Net;

namespace FrontTest.FalseService.Factory
{
    public class FalseFactoryService : HttpMessageHandler
    {
        private readonly List<HttpResponseMessage> _responseList = FalseResponseFactory.CreateResponseList();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            string path = requete.RequestUri!.AbsolutePath;

            string body = string.Empty;
            if (requete.Content != null)
            {
                body = await requete.Content.ReadAsStringAsync(cancellationToken);
            }

            if (path == "/Patients/GetByList")
            {
                if (requete.RequestUri!.Query.Contains("LastName=Inconnu"))
                    return _responseList[5];
                return _responseList[0];
            }

            if (path == "/Patients/Create" || path.StartsWith("/Patients/Update/"))
            {
                if (body.Contains("\"lastName\":\"\"") || body.Contains("\"lastName\":null"))
                    return _responseList[6];
                if (path == "/Patients/Update/99")
                    return _responseList[5];
                return _responseList[1];
            }

            if (path == "/PatientDetails/GetById/3")
                return _responseList[2];
            if (path == "/PatientDetails/GetById/4")
                return _responseList[3];
            if (path.StartsWith("/PatientDetails/GetById/"))
                return _responseList[5];

            if (path == "/Historic/Create" || path.StartsWith("/Historic/Update/"))
                return _responseList[4];

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}