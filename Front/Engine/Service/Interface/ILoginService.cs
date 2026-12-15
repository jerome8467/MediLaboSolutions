using Front.Engine.Dto.Error;
using Front.Engine.Service.Result;
using Front.Models;
using System.Security.Claims;

namespace Front.Engine.Service.Interface
{
    public interface ILoginService
    {
        Task<ServiceResult<ClaimsPrincipal, LoginErrorDto>> Login(LoginViewModel model);
    }
}