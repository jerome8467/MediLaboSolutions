using Users.Engine.Dto;
using Users.Engine.Models;

namespace Users.Engine.Service.Interface
{
    public interface IUserService
    {
        public Task<ServiceResult<UserProfilDto>> LogginUser(LoginModel loginModel);

    }
}
