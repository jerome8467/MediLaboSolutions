using System.Net;
using System.Text;

namespace FactoryTest.FalseService.DiabetesAlgorithm
{
    public static class FalseResponseDiabeteAlgorithm
    {
        public static List<HttpResponseMessage> CreateResponseList()
        {
            List<HttpResponseMessage> responseList = new List<HttpResponseMessage>
            {
                // [0] RequestExamen: 200, no trigger, no risk
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"dangerLevelValue\":0,\"dangerLevelTitle\":\"Aucun risque\"}",
                        Encoding.UTF8, "application/json")
                },

                // [1] RequestExamen: 200, borderline risk
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "{\"dangerLevelValue\":1,\"dangerLevelTitle\":\"Risque limité\"}",
                        Encoding.UTF8, "application/json")
                },

                // [2] RequestExamen: 400, invalid gender
                new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        "[{\"memberNames\":[\"Gender\"],\"errorMessage\":\"Le type de genre est invalide.\"}]",
                        Encoding.UTF8, "application/json")
                },

                // [3] RequestExamen: 401, missing or invalid token
                new HttpResponseMessage(HttpStatusCode.Unauthorized)
            };

            return responseList;
        }
    }
}