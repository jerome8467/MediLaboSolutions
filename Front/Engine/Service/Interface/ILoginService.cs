using Front.Engine.Service.Result;
using Front.Models;
using System.Security.Claims;

namespace Front.Engine.Service.Interface
{
    public interface ILoginService
    {
        Task<ServiceResult<ClaimsPrincipal, LoginErrorViewModel>> Login(LoginViewModel model);
    }
}