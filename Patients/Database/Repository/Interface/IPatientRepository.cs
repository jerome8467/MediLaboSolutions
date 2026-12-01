using Patients.Database.Entity;

namespace Patients.Database.Repository.Interface
{
    public interface IPatientRepository
    {
        public Task<int> CountAllPatients(PatientsFiltre filtre);
        public Task<IEnumerable<Patient>> GetAllPatients(PatientsFiltre filtre, int PageSize, int Page);
        public Task<Patient?> GetPatientById(int id);
        public Task AddPatient(Patient patient);
        public Task UpdatePatient (Patient patient);
    }
}
