using Factory.Engine.Models.Patient;

namespace Factory.Engine.Service.Interface
{
    public interface IPatientService
    {
        Task<HttpResponseMessage> GetAllPatients(PatientsFiltreModel filtre, string token);
        Task<HttpResponseMessage> GetPatientById(int id, string token);
        Task<HttpResponseMessage> AddPatient(PatientModel patientModel, string token);
        Task<HttpResponseMessage> UpdatePatient(PatientModel patientModel, int id, string token);
    }
}