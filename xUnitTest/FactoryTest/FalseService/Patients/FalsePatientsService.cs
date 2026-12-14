using System.Net;

namespace FactoryTest.FalseService.Patients
{
    public class FalsePatientsService : HttpMessageHandler
    {
        private readonly List<HttpResponseMessage> _responseList = FalseResponsePatients.CreateResponseList();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            if (requete.Headers.Authorization == null)
            {
                return _responseList[4];
            }

            string path = requete.RequestUri!.AbsolutePath;
            string query = requete.RequestUri!.Query;

            string body = string.Empty;
            if (requete.Content != null)
            {
                body = await requete.Content.ReadAsStringAsync(cancellationToken);
            }

            if (requete.Method == HttpMethod.Get && path.StartsWith("/Patients/GetByList"))
            {
                if (query.Contains("LastName=") && !query.Contains("LastName=Morel") && !query.Contains("LastName=Garnier"))
                {
                    return _responseList[2];
                }
                return _responseList[0];
            }
            else if (requete.Method == HttpMethod.Get && path.StartsWith("/Patients/GetById/"))
            {
                if (path != "/Patients/GetById/3")
                {
                    return _responseList[2];
                }
                return _responseList[1];
            }
            else if (requete.Method == HttpMethod.Post && path.StartsWith("/Patients/Create"))
            {
                if (body.Contains("\"lastName\":\"\""))
                {
                    return _responseList[3];
                }
                return _responseList[1];
            }
            else if (requete.Method == HttpMethod.Put && path.StartsWith("/Patients/Update/"))
            {
                if (body.Contains("\"lastName\":\"\""))
                {
                    return _responseList[3];
                }
                if (path != "/Patients/Update/3")
                {
                    return _responseList[2];
                }
                return _responseList[1];
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}