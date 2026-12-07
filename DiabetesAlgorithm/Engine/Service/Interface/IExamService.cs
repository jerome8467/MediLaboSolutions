using DiabetesAlgorithm.Engine.Dto;
using DiabetesAlgorithm.Engine.Models;
using DiabetesAlgorithm.Engine.Service.Result;

namespace DiabetesAlgorithm.Engine.Service.Interface
{
    public interface IExamService
    {
        ServiceResult<ExamResultDto> RiskCalculation(ExamRequestModel model);
    }
}