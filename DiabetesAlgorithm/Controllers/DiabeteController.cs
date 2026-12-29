using DiabetesAlgorithm.Engine.Dto;
using DiabetesAlgorithm.Engine.Models;
using DiabetesAlgorithm.Engine.Service.Interface;
using DiabetesAlgorithm.Engine.Service.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DiabetesAlgorithm.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "Praticien")]
    public class DiabeteController : ControllerBase
    {
        private readonly IExamService _examService;
        public DiabeteController(IExamService examService)
        {
            _examService = examService;
        }

        /// <summary>
        /// POST : Calculates the diabetes risk of a patient from its birthday, its gender and its notes.
        /// Returns 200 with the risk level, or 400 with the errors.
        /// </summary>
        /// <param name="model">The birthday, the gender and the commentaries of the patient.</param>
        [HttpPost("RequestExamen")]
        public IActionResult RiskCalculation([FromBody] ExamRequestModel model)
        {
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);
            if(result.Errors.Any())
                return BadRequest(result.Errors);
            return Ok(result.Data);
        }

    }
}
