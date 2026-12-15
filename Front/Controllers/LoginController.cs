using Front.Engine.Dto.Error;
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
        /// GET : Display the login page.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Patients");

            return View(new LoginViewModel());
        }

        /// <summary>
        /// POST : Send the credentials to Users and create the authentication cookie.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            ServiceResult<ClaimsPrincipal, LoginErrorDto> result = await _loginService.Login(model);
            if (result.Error != null)
            {
                ViewData["LoginErrors"] = result.Error;
                return View(model);
            }

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, result.Data!);
            return RedirectToAction("Index", "Patients");
        }

        /// <summary>
        /// POST : Delete the authentication cookie.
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