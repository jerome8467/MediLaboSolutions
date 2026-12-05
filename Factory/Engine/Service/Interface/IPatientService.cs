using Factory.Engine.Models.Patient;

namespace Factory.Engine.Service.Interface
{
    public interface IPatientService
    {
        Task<HttpResponseMessage> GetAllPatients(PatientsFiltreModel filtre, string token);
    }
}