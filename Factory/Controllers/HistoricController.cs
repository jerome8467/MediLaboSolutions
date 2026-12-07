using Factory.Engine.Models.Historic;
using Factory.Engine.Service.Interface;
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

        public HistoricController(IHistoricService historicService)
        {
            _historicService = historicService;
        }

        /// <summary>
        /// FACTORY : POST : Create note and return NoteDto.
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> AddNote([FromBody] NoteModel model)
        {
            string token = Request.Headers.Authorization.ToString();

            HttpResponseMessage reponse = await _historicService.AddNote(model, token);
            string contenu = await reponse.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)reponse.StatusCode,
                Content = contenu,
                ContentType = "application/json"
            };
        }

        /// <summary>
        /// FACTORY : PUT : Update Note and return NoteDto.
        /// </summary>
        [HttpPut("Update/{noteId}")]
        public async Task<IActionResult> UpdateNote([FromBody] NoteModelForUpdate model, string noteId)
        {
            string token = Request.Headers.Authorization.ToString();

            HttpResponseMessage reponse = await _historicService.UpdateNote(model, noteId, token);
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
