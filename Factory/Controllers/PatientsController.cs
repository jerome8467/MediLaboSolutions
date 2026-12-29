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
        /// GET : Returns one page of patients from Patients, with the totals.
        /// Returns 200 with the list, or the errors with the status code sent by Patients.
        /// </summary>
        /// <param name="filtre">The search criteria and the pagination.</param>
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
        /// POST : Creates a patient in Patients.
        /// Returns 200 with the created patient, or the errors with the status code sent by Patients.
        /// </summary>
        /// <param name="model">The patient information to create.</param>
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
        /// PUT : Updates a patient in Patients.
        /// Returns 200 with the updated patient, or the errors with the status code sent by Patients.
        /// </summary>
        /// <param name="model">The new patient information.</param>
        /// <param name="id">The id of the patient to update.</param>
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
