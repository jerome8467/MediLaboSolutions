using Front.Engine.Dto.Error;
using Front.Engine.Dto.Patient;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Patient;
using Front.Ressource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IPaginationService _paginationService;

        public PatientsController(IPatientService patientService, IPaginationService paginationService)
        {
            _patientService = patientService;
            _paginationService = paginationService;
        }

        /// <summary>
        /// GET : Displays the list of patients for the filter and the page, with the pagination.
        /// </summary>
        /// <param name="filtre">The search criteria and the pagination chosen by the user.</param>
        [HttpGet]
        public async Task<IActionResult> Index(PatientsFiltreViewModel filtre)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<PatientsListDto, List<ErrorDto>> result = await _patientService.GetAllPatients(filtre, token);

            PatientsListViewModel model = new PatientsListViewModel();
            model.Filtre = filtre;

            if (result.Error != null)
            {
                model.Errors = result.Error;
                return View(model);
            }

            model.Patients = result.Data!.Patients;
            model.Pagination = _paginationService.BuildPagination(filtre.Page, filtre.PageSize, result.Data.TotalPages, result.Data.TotalCount);

            return View(model);
        }

        /// <summary>
        /// POST : Creates a patient, then opens its details page. On failure, returns to the previous page with an error notification.
        /// </summary>
        /// <param name="patient">The patient entered in the modal.</param>
        /// <param name="returnUrl">The page to return to on failure.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientViewModel patient, string returnUrl)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.AddPatient(patient, token);

            if (result.Error != null)
            {
                List<string> messages = new List<string>();
                foreach (ErrorDto error in result.Error)
                {
                    messages.Add(error.Message ?? string.Empty);
                }

                TempData["NotificationError"] = FrontRessource.PatientCreateFailed;
                TempData["NotificationDetails"] = string.Join(" ", messages);
                return LocalRedirect(returnUrl);
            }

            TempData["NotificationSuccess"] = FrontRessource.PatientCreated;
            return RedirectToAction("Details", new { id = result.Data!.Id });
        }

        /// <summary>
        /// POST : Updates a patient, then returns to the previous page with a success or error notification.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        /// <param name="patient">The patient entered in the modal.</param>
        /// <param name="returnUrl">The page to return to.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, PatientViewModel patient, string returnUrl)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<PatientDto, List<ErrorDto>> result = await _patientService.UpdatePatient(patient, id, token);

            if (result.Error != null)
            {
                List<string> messages = new List<string>();
                foreach (ErrorDto error in result.Error)
                {
                    messages.Add(error.Message ?? string.Empty);
                }

                TempData["NotificationError"] = FrontRessource.PatientUpdateFailed;
                TempData["NotificationDetails"] = string.Join(" ", messages);
                return LocalRedirect(returnUrl);
            }

            TempData["NotificationSuccess"] = FrontRessource.PatientUpdated;
            return LocalRedirect(returnUrl);
        }

        /// <summary>
        /// GET : Displays the details page of a patient. On failure, returns to the list with an error notification.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string token = User.FindFirst("Token")!.Value;

            ServiceResult<PatientForPraticienDto, List<ErrorDto>> result = await _patientService.GetPatientDetails(id, token);

            if (result.Error != null)
            {
                List<string> messages = new List<string>();
                foreach (ErrorDto error in result.Error)
                {
                    messages.Add(error.Message ?? string.Empty);
                }

                TempData["NotificationError"] = string.Join(" ", messages);
                return RedirectToAction("Index");
            }

            return View(result.Data);
        }
    }
}