using System.Net;

namespace FrontTest.FalseService.Login
{
    public class FalseLoginService : HttpMessageHandler
    {
        private readonly List<HttpResponseMessage> _responseList = FalseResponseLogin.CreateResponseList();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            string path = requete.RequestUri!.AbsolutePath;

            string body = string.Empty;
            if (requete.Content != null)
            {
                body = await requete.Content.ReadAsStringAsync(cancellationToken);
            }

            if (requete.Method == HttpMethod.Post && path == "/Login/Access")
            {
                if (body.Contains("\"username\":\"\""))
                {
                    return _responseList[2];
                }
                if (body.Contains("\"username\":\"Serveur.Panne\""))
                {
                    return _responseList[3];
                }
                if (body.Contains("\"username\":\"Claire.Morel1984\"") && body.Contains("\"password\":\"Lyon#2026\""))
                {
                    return _responseList[0];
                }
                if (body.Contains("\"username\":\"Julien.Garnier1979\"") && body.Contains("\"password\":\"Paris#2026\""))
                {
                    return _responseList[4];
                }
                return _responseList[1];
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}