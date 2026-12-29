using Front.Engine.Dto.Error;
using Front.Engine.Dto.Historic;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Historic;
using Front.Ressource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    [Authorize(Roles = "Praticien")]
    public class HistoricController : Controller
    {
        private readonly IHistoricService _historicService;

        public HistoricController(IHistoricService historicService)
        {
            _historicService = historicService;
        }

        /// <summary>
        /// POST : Creates a note, then returns to the patient page with a success or error notification.
        /// </summary>
        /// <param name="note">The note entered in the modal.</param>
        /// <param name="returnUrl">The page to return to.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoteViewModel note, string returnUrl)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<NoteDto, List<ErrorDto>> result = await _historicService.AddNote(note, token);

            if (result.Error != null)
            {
                List<string> messages = new List<string>();
                foreach (ErrorDto error in result.Error)
                {
                    messages.Add(error.Message ?? string.Empty);
                }

                TempData["NotificationError"] = FrontRessource.NoteCreateFailed;
                TempData["NotificationDetails"] = string.Join(" ", messages);
                return LocalRedirect(returnUrl);
            }

            TempData["NotificationSuccess"] = FrontRessource.NoteCreated;
            return LocalRedirect(returnUrl);
        }

        /// <summary>
        /// POST : Updates a note, then returns to the patient page with a success or error notification.
        /// </summary>
        /// <param name="id">The id of the note.</param>
        /// <param name="note">The note entered in the modal.</param>
        /// <param name="returnUrl">The page to return to.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, NoteViewModel note, string returnUrl)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<NoteDto, List<ErrorDto>> result = await _historicService.UpdateNote(note, id, token);

            if (result.Error != null)
            {
                List<string> messages = new List<string>();
                foreach (ErrorDto error in result.Error)
                {
                    messages.Add(error.Message ?? string.Empty);
                }

                TempData["NotificationError"] = FrontRessource.NoteUpdateFailed;
                TempData["NotificationDetails"] = string.Join(" ", messages);
                return LocalRedirect(returnUrl);
            }

            TempData["NotificationSuccess"] = FrontRessource.NoteUpdated;
            return LocalRedirect(returnUrl);
        }
    }
}