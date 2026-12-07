using Historic.Engine.Dto;
using Historic.Engine.Models;
using Historic.Engine.Service.Interface;
using Historic.Engine.Service.Result;
using Historic.Ressource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Historic.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "Praticien")]
    public class HistoricController : ControllerBase
    {
        private readonly INoteService _noteService;

        public HistoricController(INoteService noteService)
        {
            _noteService = noteService;
        }

        /// <summary>
        /// GET: Returns a list notes in DTO format.
        /// </summary>
        [HttpGet("GetNotesByPatientId/{patientId}")]
        public async Task<IActionResult> GetAllNotesByPatientId(int patientId)
        {
            ServiceResult<IEnumerable<NoteDto>> notes = await _noteService.GetAllNotesByPatientId(patientId);
            if (notes.Errors.Any())
                return BadRequest(notes.Errors);

            return Ok(notes.Data);
        }

        /// <summary>
        /// POST : Create note and return NoteDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddNote([FromBody] NoteModel model)
        {
            ServiceResult<NoteDto> note = await _noteService.AddNote(model);
            if (note.Errors.Any())
                return BadRequest(note.Errors);

            return Ok(note.Data);
        }

        /// <summary>
        /// PUT : Update Note and return NoteDto.
        /// </summary>
        [HttpPut("Update/{noteId}")]
        public async Task<IActionResult> UpdateNote([FromBody] NoteModelForUpdate model, string noteId)
        {
            ServiceResult<NoteDto> note = await _noteService.UpdateNote(model, noteId);
            if (note.Errors.Any())
            {
                if(note.Errors.Any(e => e.ErrorMessage == NoteRessource.NoteNotFound))
                    return NotFound(new { message =  NoteRessource.NoteNotFound});
                else
                    return BadRequest(note.Errors);
            }

            return Ok(note.Data);
        }

    }
}
