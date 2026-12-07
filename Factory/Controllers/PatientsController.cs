using Factory.Engine.Models.Patient;
using Factory.Engine.Service.Interface;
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
        /// FACTORY : GET : Returns a list of patients in DTO format.
        /// </summary>
        [HttpGet("GetByList")]
        public async Task<IActionResult> GetAllPatients([FromQuery] PatientsFiltreModel filtre)
        {
            string token = Request.Headers.Authorization.ToString();

            HttpResponseMessage reponse = await _patientService.GetAllPatients(filtre, token);
            string contenu = await reponse.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)reponse.StatusCode,
                Content = contenu,
                ContentType = "application/json"
            };
        }  

        /// <summary>
        /// FACTORY : POST : Create Patient and return PatientDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddPatient([FromBody] PatientModel model)
        {
            string token = Request.Headers.Authorization.ToString();
            
            HttpResponseMessage reponse = await _patientService.AddPatient(model, token);
            string contenu = await reponse.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)reponse.StatusCode,
                Content = contenu,
                ContentType = "application/json"
            };
        }

        /// <summary>
        /// FACTORY : PUT : Update Patient and return PatientDto.
        /// </summary>
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdatePatient([FromBody] PatientModel model, int id)
        {
            string token = Request.Headers.Authorization.ToString();

            HttpResponseMessage reponse = await _patientService.UpdatePatient(model, id, token);
            string contenu = await reponse.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)reponse.StatusCode,
                Content = contenu,
                ContentType = "application/json"
            };
        }

    }
}
