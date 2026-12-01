using System.ComponentModel.DataAnnotations;
using Patients.Engine.Dto;
using Patients.Engine.Model;
using Patients.Engine.Service.Result;

namespace Patients.Engine.Service.Interface
{
    public interface IPatientService
    {
        public Task<ServiceListResult<IEnumerable<PatientDto>>> GetAllPatients(PatientsFiltreModel filtre);
        public Task<ServiceResult<PatientDto>> GetPatientById(int id);
        public Task<ServiceResult<PatientDto>> AddPatient(PatientModel patientModel);
        public Task<ServiceResult<PatientDto>> UpdatePatient(PatientModel patientModel, int id);

    }
}
