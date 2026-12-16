namespace FactoryTest.FalseService
{
    public class FalseUnavailableService : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage requete, CancellationToken cancellationToken)
        {
            // Simulates a stopped microservice : no answer, the connection fails
            throw new HttpRequestException("Connection refused");
        }
    }
}