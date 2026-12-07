using Factory.Engine.Dto;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;

namespace Factory.Engine.Service
{
    public class PatientDetailsService : IPatientDetailsService
    {

        private readonly IPatientService _patientService;

        public PatientDetailsService(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<ServiceResult<PatientDto>> GetPatientDetailsById(int id, string role, string token)
        {
            
        }
    }
}
