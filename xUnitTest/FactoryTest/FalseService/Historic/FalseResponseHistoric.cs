using System.Net;
using System.Text;

namespace FactoryTest.FalseService.Historic
{
    public static class FalseResponseHistoric
    {
        public static List<HttpResponseMessage> CreateResponseList()
        {
            List<HttpResponseMessage> responseList = new List<HttpResponseMessage>
            {
                // [0] GetNotesByPatientId: 200, two notes for patient 3
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "[" +
                        "{\"id\":\"6759a1f2c3d4e5f601234567\",\"patientId\":3,\"creationDate\":\"2024-06-18T00:00:00Z\",\"modificationDate\":null,\"commentary\":\"Bilan sanguin : cholestérol légèrement élevé.\"}," +
                        "{\"id\":\"6759a1f2c3d4e5f601234568\",\"patientId\":3,\"creationDate\":\"2025-11-05T00:00:00Z\",\"modificationDate\":null,\"commentary\":\"La patiente signale des vertiges en se levant le matin.\"}" +
                        "]",
                        Encoding.UTF8, "application/json")
                },

                // [1] Create: 200, new note
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":\"6759a1f2c3d4e5f601234569\",\"patientId\":3,\"creationDate\":\"2026-12-14T09:30:00Z\",\"modificationDate\":null,\"commentary\":\"Prise de poids de six kilos en un an.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [2] Update: 200, updated note
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"id\":\"6759a1f2c3d4e5f601234567\",\"patientId\":3,\"creationDate\":\"2024-06-18T00:00:00Z\",\"modificationDate\":\"2026-12-14T09:30:00Z\",\"commentary\":\"Cholestérol élevé confirmé, régime alimentaire prescrit.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [3] GetNotesByPatientId: 200, patient without notes
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "[]",
                        Encoding.UTF8, "application/json")
                },

                // [4] Create or Update: 400, invalid model
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "[{\"memberNames\":[\"Commentary\"],\"errorMessage\":\"La note est obligatoire.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [5] Update: 400, invalid note id
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "[{\"memberNames\":[],\"errorMessage\":\"L'identifiant de la note est invalide.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [6] Update: 404, note not found
                new HttpResponseMessage(HttpStatusCode.NotFound)
                {
                    Content = new StringContent(
                        "{\"message\":\"Note introuvable.\"}",
                        Encoding.UTF8, "application/json")
                },

                // [7] All routes: 401, missing or invalid token
                new HttpResponseMessage(HttpStatusCode.Unauthorized)
            };

            return responseList;
        }
    }
}