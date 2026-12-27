using Microsoft.AspNetCore.Mvc;
using Users.Engine.Dto;
using Users.Engine.Models;
using Users.Engine.Service.Interface;
using Users.Engine.Service.Result;

namespace Users.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly ILoginService _loginService;

        public LoginController (ILoginService loginService)
        {
            _loginService = loginService;
        }

        /// <summary>
        /// POST : Logs the user in with its credentials.
        /// Returns 200 with the user profile and its token, or 401 with the errors.
        /// </summary>
        /// <param name="model">The credentials sent by the Front (username and password).</param>
        [HttpPost("Access")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            ServiceResult<UserProfilDto> serviceResult = await _loginService.LogginUser(model);
            if(serviceResult.Data?.Token == null)
                return Unauthorized(serviceResult.Errors);

            return Ok(serviceResult.Data);
        }

    }
}
