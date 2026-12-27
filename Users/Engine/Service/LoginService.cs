using System.ComponentModel.DataAnnotations;
using Users.Database.Entity;
using Users.Database.Repository.Interface;
using Users.Engine.Dto;
using Users.Engine.Models;
using Users.Engine.Service.Interface;
using Users.Engine.Service.Result;
using Users.Ressource;

namespace Users.Engine.Service
{
    public class LoginService : ILoginService
    {
        private readonly TokenService _tokenService;
        private readonly ILoginRepository _loginRepository;

        public LoginService(TokenService tokenService, ILoginRepository loginRepository)
        {
            _tokenService = tokenService;
            _loginRepository = loginRepository;
        }

        /// <summary>
        /// Validates the credentials, checks the username and the password, then gets the role of the user.
        /// If everything is valid, generates the JWT token and returns the user profile.
        /// </summary>
        /// <param name="loginModel">The credentials sent by the Front (username and password).</param>
        /// <returns>The user profile with its token, or the validation errors.</returns>
        public async Task<ServiceResult<UserProfilDto>> LogginUser(LoginModel loginModel)
        {
            ValidationContext context = new ValidationContext(loginModel);
            ServiceResult<UserProfilDto> result = new ServiceResult<UserProfilDto>();

            if (!Validator.TryValidateObject(loginModel, context, result.Errors, true))
                return result;

            UserAccount? userAccount = await _loginRepository.FindUserByUserName(loginModel.Username);
            if(userAccount == null)
            {
                result.Errors.Add(new ValidationResult(UserRessource.InvalidCredentials));
                return result;
            }

            bool checkingPassword = await _loginRepository.CheckPassword(userAccount, loginModel.Password);
            if(!checkingPassword)
            {
                result.Errors.Add(new ValidationResult(UserRessource.InvalidCredentials));
                return result;
            }

            string? role = await _loginRepository.GetRoleByUser(userAccount);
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
