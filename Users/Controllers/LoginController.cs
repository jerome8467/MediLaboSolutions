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
        /// POST : Login for access app.
        /// </summary>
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
