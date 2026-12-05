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
    }
}
