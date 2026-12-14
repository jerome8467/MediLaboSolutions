using DiabetesAlgorithm.Engine.Dto;
using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Engine.Models;
using DiabetesAlgorithmTest.FalseData;
using DiabetesAlgorithmTest.Integration.Outils;
using System.Net;
using System.Net.Http.Json;

namespace DiabetesAlgorithmTest.Integration
{
    public class DiabeteControllerTest : IDisposable
    {
        private readonly List<ExamRequestModel> _examRequestList;
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public DiabeteControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _examRequestList = ExamRequestFalseData.CreateExamRequestList();
            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_RiskCalculation_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            // [0] Male, 25 years old, 3 triggers (Fumeur, Poids, Cholestérol) -> InDanger
            ExamRequestModel model = _examRequestList[0];

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Diabete/RequestExamen", model, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_RiskCalculation_WrongRole()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            // [0] Male, 25 years old, 3 triggers (Fumeur, Poids, Cholestérol) -> InDanger
            ExamRequestModel model = _examRequestList[0];

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Diabete/RequestExamen", model, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Controller_RiskCalculation_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            // [0] Male, 25 years old, 3 triggers (Fumeur, Poids, Cholestérol) -> InDanger
            ExamRequestModel model = _examRequestList[0];

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Diabete/RequestExamen", model, TestContext.Current.CancellationToken);
            ExamResultDto? result = await response.Content.ReadFromJsonAsync<ExamResultDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {result?.DangerLevelValue} - {result?.DangerLevelTitle}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result);
            Assert.Equal(DangerLevel.InDanger, result?.DangerLevelValue);
        }

        [Fact]
        public async Task Controller_RiskCalculation_InvalidModel()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            // [0] Male, 25 years old, Gender removed -> invalid model
            ExamRequestModel model = _examRequestList[0];
            model.Gender = null;

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Diabete/RequestExamen", model, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}