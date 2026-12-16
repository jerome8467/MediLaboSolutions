using System.Net;
using System.Text;

namespace FrontTest.FalseService.Login
{
    public static class FalseResponseLogin
    {
        public static List<HttpResponseMessage> CreateResponseList()
        {
            List<HttpResponseMessage> responseList = new List<HttpResponseMessage>
            {
                // [0] Login/Access: 200, profile with token
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"userName\":\"Claire.Morel1984\",\"firstName\":\"Claire\",\"lastName\":\"Morel\",\"role\":\"Organisateur\",\"token\":\"eyJ-faux-jeton-1\"}",
                        Encoding.UTF8, "application/json")
                },

                // [1] Login/Access: 401, invalid credentials
                new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent(
                        "[{\"memberNames\":[],\"errorMessage\":\"Identifiant ou mot de passe incorrect.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [2] Login/Access: 400, empty username
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "{\"title\":\"One or more validation errors occurred.\",\"status\":400,\"errors\":{\"Username\":[\"L'identifiant est obligatoire.\"]}}",
                        Encoding.UTF8, "application/json")
                },

                // [3] Login/Access: 500, server error without body
                new HttpResponseMessage(HttpStatusCode.InternalServerError),

                // [4] Login/Access: 200, practitioner profile with token
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"userName\":\"Julien.Garnier1979\",\"firstName\":\"Julien\",\"lastName\":\"Garnier\",\"role\":\"Praticien\",\"token\":\"eyJ-faux-jeton-2\"}",
                        Encoding.UTF8, "application/json")
                }
            };

            return responseList;
        }
    }
}
