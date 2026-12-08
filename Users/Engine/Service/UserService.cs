using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Users.Database.Entity;
using Users.Engine.Dto;
using Users.Engine.Models;
using Users.Engine.Service.Interface;
using Users.Engine.Service.Result;
using Users.Ressource;

namespace Users.Engine.Service
{
    public class UserService : IUserService
    {
        private readonly TokenService _tokenService;
        private readonly UserManager<UserAccount> _userManager;

        public UserService(TokenService tokenService, UserManager<UserAccount> userManager)
        {
            _tokenService = tokenService;
            _userManager = userManager;
        }

        public async Task<ServiceResult<UserProfilDto>> LogginUser(LoginModel loginModel)
        {
            ValidationContext context = new ValidationContext(loginModel);
            ServiceResult<UserProfilDto> result = new ServiceResult<UserProfilDto>();

            if (!Validator.TryValidateObject(loginModel, context, result.Errors, true))
                return result;

            UserAccount? userAccount = await _userManager.FindByNameAsync(loginModel.Username);
            if(userAccount == null)
            {
                result.Errors.Add(new ValidationResult(UserRessource.InvalidCredentials));
                return result;
            }

            bool checkingPassword = await _userManager.CheckPasswordAsync(userAccount, loginModel.Password);
            if(!checkingPassword)
            {
                result.Errors.Add(new ValidationResult(UserRessource.InvalidCredentials));
                return result;
            }

            IList<string> roles = await _userManager.GetRolesAsync(userAccount);
            string? role = roles.FirstOrDefault();
            if(role == null)
            {
                result.Errors.Add(new ValidationResult(UserRessource.RoleNotAssigned));
                return result;
            }

            string token = _tokenService.GenerateToken(userAccount, role);

            result.Data = MappingIdentityToDto(userAccount, role, token);
            return result;

        }

        ///////////////// PRIVATE MAPPING /////////////////

        private static UserProfilDto MappingIdentityToDto(UserAccount userAccount, string role, string token)
        {
            UserProfilDto dto = new UserProfilDto
            {
                UserName = userAccount.UserName!,
                FirstName = userAccount.FirstName,
                LastName = userAccount.LastName,
                Role = role,
                Token = token
            };

            return dto;
        }

    }
}
