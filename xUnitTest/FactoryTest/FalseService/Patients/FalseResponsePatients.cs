using System.Net;
using System.Text;

namespace FactoryTest.FalseService.Patients
{
    public static class FalseResponsePatients
    {
        public static List<HttpResponseMessage> CreateResponseList()
        {
            List<HttpResponseMessage> responseList = new List<HttpResponseMessage>
            {
                // [0] GetByList: 200, two patients on one page
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"patients\":[" +
                        "{\"id\":1,\"firstName\":\"Claire\",\"lastName\":\"Morel\",\"birthday\":\"1984-03-22\",\"gender\":{\"genderValue\":0,\"genderTitle\":\"Femme\"},\"street\":\"12 Rue Victor Hugo\",\"postalCode\":\"69002\",\"city\":\"Lyon\",\"phoneNumber\":\"+33 6 45 12 78 90\"}," +
                        "{\"id\":2,\"firstName\":\"Julien\",\"lastName\":\"Garnier\",\"birthday\":\"1979-11-05\",\"gender\":{\"genderValue\":1,\"genderTitle\":\"Homme\"},\"street\":null,\"postalCode\":null,\"city\":null,\"phoneNumber\":null}" +
                        "],\"totalPages\":1,\"totalCount\":2}",
                        Encoding.UTF8, "application/json")
                },

                // [1] GetById, Create or Update: 200, one patient
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":3,\"firstName\":\"Sophie\",\"lastName\":\"Renard\",\"birthday\":\"1990-07-14\",\"gender\":{\"genderValue\":0,\"genderTitle\":\"Femme\"},\"street\":\"5 Rue des Lilas\",\"postalCode\":\"69003\",\"city\":\"Lyon\",\"phoneNumber\":\"+33 6 12 34 56 78\"}",
                        Encoding.UTF8, "application/json")
                },

                // [2] GetByList, GetById or Update: 404, patient not found
                new HttpResponseMessage(HttpStatusCode.NotFound)
                {
                    Content = new StringContent(
                        "{\"message\":\"Patient introuvable.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [3] Create or Update: 400, invalid model
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "[{\"memberNames\":[\"LastName\"],\"errorMessage\":\"Le nom est obligatoire.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [4] All routes: 401, missing or invalid token
                new HttpResponseMessage(HttpStatusCode.Unauthorized)
            };

            return responseList;
        }
    }
}