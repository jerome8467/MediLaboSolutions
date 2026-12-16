using Front.Engine.Dto.Error;
using Front.Engine.Dto.Patient;
using Front.Engine.Service.Result;
using Front.Models.Patient;

namespace Front.Engine.Service.Interface
{
    public interface IPatientService
    {
        Task<ServiceResult<PatientsListDto, List<ErrorDto>>> GetAllPatients(PatientsFiltreViewModel filtre, string token);
        Task<ServiceResult<PatientDto, List<ErrorDto>>> AddPatient(PatientViewModel patient, string token);
        Task<ServiceResult<PatientDto, List<ErrorDto>>> UpdatePatient(PatientViewModel patient, int id, string token);
        Task<ServiceResult<PatientForPraticienDto, List<ErrorDto>>> GetPatientDetails(int id, string token);
    }
}