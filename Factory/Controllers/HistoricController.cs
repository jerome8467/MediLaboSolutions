using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Factory.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "Praticien")]
    public class HistoricController : ControllerBase
    {
        private readonly IHistoricService _historicService;
        private readonly IHistoricOrchestratorService _historicOrchestratorService;

        public HistoricController(IHistoricService historicService, IHistoricOrchestratorService historicFactoryService)
        {
            _historicService = historicService;
            _historicOrchestratorService = historicFactoryService;
        }

        /// <summary>
        /// FACTORY : POST : Create note and return NoteDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddNote([FromBody] NoteModel model)
        {
            string token = Request.Headers.Authorization.ToString();

            ServiceResult<NoteDto> result = await _historicOrchestratorService.CreateNoteAfterCheckPatientId(model, token);

            if (result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

        /// <summary>
        /// FACTORY : PUT : Update Note and return NoteDto.
        /// </summary>
        [HttpPut("Update/{noteId}")]
        public async Task<IActionResult> UpdateNote([FromBody] NoteModelForUpdate model, string noteId)
        {
            string token = Request.Headers.Authorization.ToString();

            ServiceResult<NoteDto> result = await _historicService.UpdateNote(model, noteId, token);

            if (result.Errors != null)
                return StatusCode(result.StatusCode, result.Errors);

            return Ok(result.Data);
        }

    }
}
