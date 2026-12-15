using Factory.Engine.Dto.DiabetesAlgorithm;
using Factory.Engine.Models;
using Factory.Engine.Service.Result;

namespace Factory.Engine.Service.Interface
{
    public interface IDiabetesAlgorithmService
    {
        Task<ServiceResult<ExamResultDto>> DiabeteResultRequest(ExamRequestModel examRequest, string token);
    }
}
