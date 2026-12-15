using Factory.Engine.Dto.Patient;
using Factory.Engine.Models.Patient;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Factory.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "Organisateur,Praticien")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        /// <summary>
        /// FACTORY : GET : Returns a list of patients (PatientsListDto).
        /// </summary>
        [HttpGet("GetByList")]
        public async Task<IActionResult> GetAllPatients([FromQuery] PatientsFiltreModel filtre)
        {
            string token = Request.Headers.Authorization.ToString();

            ServiceResult<PatientsListDto> result = await _patientService.GetAllPatients(filtre, token);

            if (result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

        /// <summary>
        /// FACTORY : POST : Create Patient and return PatientDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddPatient([FromBody] PatientModel model)
        {
            string token = Request.Headers.Authorization.ToString();

            ServiceResult<PatientDto> result = await _patientService.AddPatient(model, token);

            if (result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

        /// <summary>
        /// FACTORY : PUT : Update Patient and return PatientDto.
        /// </summary>
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdatePatient([FromBody] PatientModel model, int id)
        {
            string token = Request.Headers.Authorization.ToString();

            ServiceResult<PatientDto> result = await _patientService.UpdatePatient(model, id, token);

            if (result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

    }
}
