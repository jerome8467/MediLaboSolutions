using System.Net;
using System.Text;

namespace FrontTest.FalseService.Factory
{
    public static class FalseResponseFactory
    {
        public static List<HttpResponseMessage> CreateResponseList()
        {
            List<HttpResponseMessage> responseList = new List<HttpResponseMessage>
            {
                // [0] 200: list of patients
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"patients\":[" +
                        "{\"id\":1,\"firstName\":\"Claire\",\"lastName\":\"Morel\",\"birthday\":\"1984-03-22\",\"gender\":{\"genderValue\":0,\"genderTitle\":\"Femme\"},\"street\":\"12 Rue Victor Hugo\",\"postalCode\":\"69002\",\"city\":\"Lyon\",\"phoneNumber\":\"+33 6 45 12 78 90\"}," +
                        "{\"id\":2,\"firstName\":\"Julien\",\"lastName\":\"Garnier\",\"birthday\":\"1979-11-05\",\"gender\":{\"genderValue\":1,\"genderTitle\":\"Homme\"},\"street\":null,\"postalCode\":null,\"city\":null,\"phoneNumber\":null}" +
                        "],\"totalPages\":1,\"totalCount\":2}",
                        Encoding.UTF8, "application/json")
                },

                // [1] 200: one patient
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":3,\"firstName\":\"Sophie\",\"lastName\":\"Renard\",\"birthday\":\"1990-07-14\",\"gender\":{\"genderValue\":0,\"genderTitle\":\"Femme\"},\"street\":\"5 Rue des Lilas\",\"postalCode\":\"69003\",\"city\":\"Lyon\",\"phoneNumber\":\"+33 6 12 34 56 78\"}",
                        Encoding.UTF8, "application/json")
                },

                // [2] 200: full patient file (notes and risk)
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":3,\"firstName\":\"Sophie\",\"lastName\":\"Renard\",\"birthday\":\"1990-07-14\",\"gender\":{\"genderValue\":0,\"genderTitle\":\"Femme\"},\"street\":\"5 Rue des Lilas\",\"postalCode\":\"69003\",\"city\":\"Lyon\",\"phoneNumber\":\"+33 6 12 34 56 78\"," +
                        "\"historics\":[{\"id\":\"6758a1f2c3d4e5f6a7b8c9d0\",\"patientId\":3,\"creationDate\":\"2026-12-02T09:30:00\",\"modificationDate\":null,\"commentary\":\"Hémoglobine A1C au-dessus des valeurs de référence.\"}]," +
                        "\"historicsError\":null,\"diabeteResult\":{\"dangerLevelValue\":2,\"dangerLevelTitle\":\"En danger\"},\"diabeteResultError\":null}",
                        Encoding.UTF8, "application/json")
                },

                // [3] 200: patient file with notes unavailable
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":4,\"firstName\":\"Lucas\",\"lastName\":\"Moreau\",\"birthday\":\"1985-11-03\",\"gender\":{\"genderValue\":1,\"genderTitle\":\"Homme\"},\"street\":null,\"postalCode\":null,\"city\":null,\"phoneNumber\":null," +
                        "\"historics\":null,\"historicsError\":\"Le service des notes est momentanément indisponible. Veuillez réessayer plus tard.\"," +
                        "\"diabeteResult\":null,\"diabeteResultError\":\"Le risque de diabète ne peut pas être évalué sans l'historique des notes.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [4] 200: one note
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":\"6761b3e4f5a6b7c8d9e0f1a2\",\"patientId\":3,\"creationDate\":\"2026-12-16T09:15:00\",\"modificationDate\":null,\"commentary\":\"La patiente signale des vertiges en se levant le matin.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [5] 404: not found
                new HttpResponseMessage(HttpStatusCode.NotFound)
                {
                    Content = new StringContent(
                        "[{\"field\":null,\"message\":\"Patient introuvable.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [6] 400: invalid field
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "[{\"field\":\"LastName\",\"message\":\"Le nom est obligatoire.\"}]",
                        Encoding.UTF8, "application/json")
                }
            };

            return responseList;
        }
    }
}