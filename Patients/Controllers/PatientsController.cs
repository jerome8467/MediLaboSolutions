using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Patients.Engine.Dto;
using Patients.Engine.Models;
using Patients.Engine.Service.Interface;
using Patients.Engine.Service.Result;
using Patients.Ressource;

namespace Patients.Controllers
{

    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Organisateur,Praticien")]
    public class PatientsController : ControllerBase
    {

        private readonly IPatientService _PatientService;

        public PatientsController(IPatientService PatientService)
        {
            _PatientService = PatientService;
        }

        /// <summary>
        /// GET : Returns one page of patients that match the filter.
        /// Returns 200 with the patients and the totals, 404 if no patient matches, or 400 with the errors.
        /// </summary>
        /// <param name="filtre">The search criteria and the pagination.</param>
        [HttpGet("GetByList")]
        public async Task<IActionResult> GetAllPatients([FromQuery] PatientsFiltreModel filtre)
        {
            ServiceListResult<IEnumerable<PatientDto>> patients = await _PatientService.GetAllPatients(filtre);
            if (patients.Errors.Any())
            {
                if (patients.Errors.Any(e => e.ErrorMessage == PatientRessource.PatientNotFound))
                    return NotFound(new { message = PatientRessource.PatientNotFound });
                else
                    return BadRequest(patients.Errors);
            }

            return Ok(new { patients = patients.Data, TotalPages = patients.TotalPages, TotalCount = patients.TotalCount });
         }

        /// <summary>
        /// GET : Returns one patient by its id.
        /// Returns 200 with the patient, or 404 if the patient does not exist.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            ServiceResult<PatientDto> patient = await _PatientService.GetPatientById(id);
            if (patient.Errors.Any())
                return NotFound(new { message = PatientRessource.PatientNotFound });
            return Ok(patient.Data);
        }

        /// <summary>
        /// POST : Creates a patient.
        /// Returns 200 with the created patient, or 400 with the errors.
        /// </summary>
        /// <param name="model">The patient information to create.</param>
        [HttpPost("Create")]
        public async Task<IActionResult> AddPatient([FromBody] PatientModel model)
        {
            ServiceResult<PatientDto> patient = await _PatientService.AddPatient(model);
            if (patient.Errors.Any())
                return BadRequest(patient.Errors);
            return Ok(patient.Data);
        }

        /// <summary>
        /// PUT : Updates a patient.
        /// Returns 200 with the updated patient, 404 if the patient does not exist, or 400 with the errors.
        /// </summary>
        /// <param name="model">The new patient information.</param>
        /// <param name="id">The id of the patient to update.</param>
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdatePatient([FromBody] PatientModel model, int id)
        {
            ServiceResult<PatientDto> patient = await _PatientService.UpdatePatient(model, id);
            if (patient.Errors.Any())
            {
                if (patient.Errors.Any(e => e.ErrorMessage == PatientRessource.PatientNotFound))
                    return NotFound(new { message = PatientRessource.PatientNotFound });
                else
                    return BadRequest(patient.Errors);
            }
            return Ok(patient.Data);
        }

    }
}
