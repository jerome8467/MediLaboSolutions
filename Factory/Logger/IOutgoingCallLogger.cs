namespace Factory.Logger
{
    public interface IOutgoingCallLogger
    {
        Task LogCall(string microservice, string url, HttpResponseMessage reponse);
    }
}
