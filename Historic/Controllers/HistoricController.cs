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
        /// GET : Returns all the notes of a patient.
        /// Returns 200 with the notes (empty list if the patient has none).
        /// </summary>
        /// <param name="patientId">The id of the patient.</param>
        [HttpGet("GetNotesByPatientId/{patientId}")]
        public async Task<IActionResult> GetAllNotesByPatientId(int patientId)
        {
            ServiceResult<IEnumerable<NoteDto>> notes = await _noteService.GetAllNotesByPatientId(patientId);
            if (notes.Errors.Any())
                return BadRequest(notes.Errors);

            return Ok(notes.Data);
        }

        /// <summary>
        /// POST : Creates a note for a patient.
        /// Returns 200 with the created note, or 400 with the errors.
        /// </summary>
        /// <param name="model">The patient id and the commentary.</param>
        [HttpPost("Create")]
        public async Task<IActionResult> AddNote([FromBody] NoteModel model)
        {
            ServiceResult<NoteDto> note = await _noteService.AddNote(model);
            if (note.Errors.Any())
                return BadRequest(note.Errors);

            return Ok(note.Data);
        }

        /// <summary>
        /// PUT : Updates the commentary of a note.
        /// Returns 200 with the updated note, 404 if the note does not exist, or 400 with the errors.
        /// </summary>
        /// <param name="model">The new commentary.</param>
        /// <param name="noteId">The id of the note (MongoDB ObjectId, as a string).</param>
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
