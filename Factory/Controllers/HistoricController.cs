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
        /// POST : Checks that the patient exists in Patients, then creates the note in Historic.
        /// Returns 200 with the created note, or the errors with their status code.
        /// </summary>
        /// <param name="model">The patient id and the commentary.</param>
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
        /// PUT : Updates the commentary of a note in Historic.
        /// Returns 200 with the updated note, or the errors with the status code sent by Historic.
        /// </summary>
        /// <param name="model">The new commentary.</param>
        /// <param name="noteId">The id of the note.</param>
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
