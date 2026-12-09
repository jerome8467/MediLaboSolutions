using Factory.Engine.Dto;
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
        /// FACTORY : GET : Returns one patient in DTO format.
        /// </summary>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            string token = Request.Headers.Authorization.ToString();
            string role = User.FindFirst(ClaimTypes.Role)!.Value;

            ServiceResult<PatientDto> result = await _patientDetails.GetPatientDetailsById(id, role, token);
            
            if(result.Error != null)
            {
                return new ContentResult
                {
                    StatusCode = result.StatusCode,
                    Content = result.Error,
                    ContentType = "application/json"
                };
            }

            return Ok(result.Data);
        }

    }
}
