using Factory.Engine.Dto.Patient;
using Factory.Engine.Models.Patient;
using Factory.Engine.Service.Result;

namespace Factory.Engine.Service.Interface
{
    public interface IPatientService
    {
        Task<ServiceResult<PatientsListDto>> GetAllPatients(PatientsFiltreModel filtre, string token);
        Task<ServiceResult<PatientDto>> GetPatientById(int id, string token);
        Task<ServiceResult<PatientDto>> AddPatient(PatientModel patientModel, string token);
        Task<ServiceResult<PatientDto>> UpdatePatient(PatientModel patientModel, int id, string token);
    }
}
