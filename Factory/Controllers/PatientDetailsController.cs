using Factory.Engine.Dto.Patient;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Factory.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "Organisateur,Praticien")]
    public class PatientDetailsController : ControllerBase
    {
        private readonly IPatientDetailsOrchestratorService _patientDetails;

        public PatientDetailsController(IPatientDetailsOrchestratorService patientDetails)
        {
            _patientDetails = patientDetails;
        }

        /// <summary>
        /// GET : Returns the file of a patient according to the role: the profile only for the Organisateur,
        /// the profile, the notes and the diabetes risk for the Praticien.
        /// Returns 200 with the file, or the errors with the status code sent by Patients.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            string token = Request.Headers.Authorization.ToString();
            string role = User.FindFirst(ClaimTypes.Role)!.Value;

            ServiceResult<PatientDto> result = await _patientDetails.GetPatientDetailsById(id, role, token);
            
            if(result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

    }
}
