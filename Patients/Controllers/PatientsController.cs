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
        /// GET: Returns a list of patients in DTO format.
        /// </summary>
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
        /// GET: Returns one patient in DTO format.
        /// </summary>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            ServiceResult<PatientDto> patient = await _PatientService.GetPatientById(id);
            if (patient.Errors.Any())
                return NotFound(new { message = PatientRessource.PatientNotFound });
            return Ok(patient.Data);
        }

        /// <summary>
        /// Post: Create Patient and return PatientDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddPatient([FromBody] PatientModel model)
        {
            ServiceResult<PatientDto> patient = await _PatientService.AddPatient(model);
            if (patient.Errors.Any())
                return BadRequest(patient.Errors);
            return Ok(patient.Data);
        }

        /// <summary>
        /// Put: Update Patient and return PatientDto.
        /// </summary>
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
