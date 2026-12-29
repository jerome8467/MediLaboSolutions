using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Front.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        /// <summary>
        /// GET : Displays the login page, or opens the patients list if the user is already logged in.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Patients");

            return View(new LoginViewModel());
        }

        /// <summary>
        /// POST : Sends the credentials, creates the authentication cookie, then opens the patients list.
        /// On failure, displays the login page again with the errors.
        /// </summary>
        /// <param name="model">The username and password entered by the user.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = await _loginService.Login(model);
            if (result.Error != null)
            {
                ViewData["LoginErrors"] = result.Error;
                return View(model);
            }

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, result.Data!);
            return RedirectToAction("Index", "Patients");
        }

        /// <summary>
        /// POST : Deletes the authentication cookie, then returns to the login page.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
    }
}