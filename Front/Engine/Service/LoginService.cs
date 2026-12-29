using Front.Engine.Dto;
using Front.Engine.Dto.Error;
using Front.Engine.Outils;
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
        private readonly ILogger<LoginService> _logger;

        public LoginService(HttpClient httpClient, ILogger<LoginService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Sends the credentials to Users through the Gateway, converts the errors for the login page,
        /// and builds the claims of the authentication cookie (profile + token).
        /// </summary>
        /// <param name="model">The username and password entered by the user.</param>
        /// <returns>The ClaimsPrincipal of the user, or the login errors.</returns>
        public async Task<ServiceResult<ClaimsPrincipal, LoginErrorViewModel>> Login(LoginViewModel model)
        {
            ServiceResult<ClaimsPrincipal, LoginErrorViewModel> result = new ServiceResult<ClaimsPrincipal, LoginErrorViewModel>();
            LoginErrorViewModel errors = new LoginErrorViewModel();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, "Login/Access");
            requete.Content = JsonContent.Create(model);

            // USERS
            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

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