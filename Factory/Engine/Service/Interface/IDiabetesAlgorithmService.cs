using Factory.Engine.Models;

namespace Factory.Engine.Service.Interface
{
    public interface IDiabetesAlgorithmService
    {
        Task<HttpResponseMessage> DiabeteResultRequest (ExamRequestModel examRequest, string token);
    }
}
