using Front.Engine.Dto;
using Front.Engine.Dto.Error;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models;
using Front.Ressource;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace Front.Engine.Service
{
    public class LoginService : ILoginService
    {
        private readonly HttpClient _httpClient;

        public LoginService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ServiceResult<ClaimsPrincipal, LoginErrorDto>> Login(LoginViewModel model)
        {
            ServiceResult<ClaimsPrincipal, LoginErrorDto> result = new ServiceResult<ClaimsPrincipal, LoginErrorDto>();
            LoginErrorDto errors = new LoginErrorDto();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, "Login/Access");
            requete.Content = JsonContent.Create(model);

            // USERS
            HttpResponseMessage reponse;
            try
            {
                reponse = await _httpClient.SendAsync(requete);
            }
            catch (HttpRequestException)
            {
                errors.General = LoginRessource.ServiceUnavailable;
                result.Error = errors;
                return result;
            }

            // ERRORS SENT BY USERS
            if (!reponse.IsSuccessStatusCode)
            {
                // 401 : error without field (invalid credentials, no role)
                if (reponse.StatusCode == HttpStatusCode.Unauthorized)
                {
                    List<ErrorDto>? listErrors = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
                    if (listErrors != null && listErrors.Count > 0)
                        errors.General = listErrors[0].ErrorMessage;
                }
                // 400 : errors placed on a field (Username, Password)
                else if (reponse.StatusCode == HttpStatusCode.BadRequest)
                {
                    ValidationProblemDetails? problem = await reponse.Content.ReadFromJsonAsync<ValidationProblemDetails>();
                    if (problem != null)
                    {
                        if (problem.Errors.TryGetValue("Username", out string[]? usernameErrors))
                            errors.Username = usernameErrors[0];

                        if (problem.Errors.TryGetValue("Password", out string[]? passwordErrors))
                            errors.Password = passwordErrors[0];
                    }
                }

                // Unreadable answer or other code
                if (errors.General == null && errors.Username == null && errors.Password == null)
                    errors.General = LoginRessource.ServiceUnavailable;

                result.Error = errors;
                return result;
            }

            // PROFIL
            UserProfilDto? profil = await reponse.Content.ReadFromJsonAsync<UserProfilDto>();
            if (profil == null)
            {
                errors.General = LoginRessource.ServiceUnavailable;
                result.Error = errors;
                return result;
            }

            // CLAIMS FOR THE AUTHENTICATION COOKIE
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, profil.UserName),
                new Claim(ClaimTypes.GivenName, profil.FirstName),
                new Claim(ClaimTypes.Surname, profil.LastName),
                new Claim(ClaimTypes.Role, profil.Role),
                new Claim("Token", profil.Token)
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            result.Data = new ClaimsPrincipal(identity);
            return result;
        }
    }
}