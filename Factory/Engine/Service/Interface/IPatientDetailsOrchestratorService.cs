using Factory.Engine.Dto.Patient;
using Factory.Engine.Service.Result;

namespace Factory.Engine.Service.Interface
{
    public interface IPatientDetailsOrchestratorService
    {
        Task<ServiceResult<PatientDto>> GetPatientDetailsById(int id, string role, string token);
    }
}
