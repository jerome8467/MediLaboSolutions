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