using Users.Engine.Dto;
using Users.Engine.Models;
using Users.Engine.Service.Result;

namespace Users.Engine.Service.Interface
{
    public interface IUserService
    {
        public Task<ServiceResult<UserProfilDto>> LogginUser(LoginModel loginModel);

    }
}
