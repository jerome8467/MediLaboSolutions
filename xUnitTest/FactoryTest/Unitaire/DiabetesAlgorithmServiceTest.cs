using Factory.Engine.Dto;
using Factory.Engine.Enums;
using Factory.Engine.Models;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Logger;
using FactoryTest.FalseService.DiabetesAlgorithm;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Unitaire
{
    public class DiabetesAlgorithmServiceTest
    {
        private readonly IDiabetesAlgorithmService _diabetesAlgorithmService;
        private readonly string _token = "Bearer eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public DiabetesAlgorithmServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalseDiabetesAlgorithmService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            IOutgoingCallLogger logger = new OutgoingCallLogger(NullLogger<OutgoingCallLogger>.Instance, new HttpContextAccessor());

            _diabetesAlgorithmService = new DiabetesAlgorithmService(httpClient, logger);
        }

        [Fact]
        public async Task Service_DiabeteResultRequest_NoCommentary_None()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = new DateOnly(1984, 3, 22),
                Gender = Genders.Female,
                CommentaryList = new List<string>()
            };

            // ACT
            HttpResponseMessage result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);
            ExamResultDto? exam = await result.Content.ReadFromJsonAsync<ExamResultDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {exam?.DangerLevelValue} - {exam?.DangerLevelTitle}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(exam);
            Assert.Equal(DangerLevel.None, exam!.DangerLevelValue);
            Assert.Equal("Aucun risque", exam.DangerLevelTitle);
        }

        [Fact]
        public async Task Service_DiabeteResultRequest_WithCommentary_Borderline()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = new DateOnly(1979, 11, 5),
                Gender = Genders.Male,
                CommentaryList = new List<string>
                {
                    "Le patient déclare être fumeur depuis quinze ans.",
                    "Bilan sanguin : cholestérol légèrement élevé.",
                    "Prise de poids de six kilos en un an."
                }
            };

            // ACT
            HttpResponseMessage result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);
            ExamResultDto? exam = await result.Content.ReadFromJsonAsync<ExamResultDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {exam?.DangerLevelValue} - {exam?.DangerLevelTitle}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(exam);
            Assert.Equal(DangerLevel.Borderline, exam!.DangerLevelValue);
            Assert.Equal("Risque limité", exam.DangerLevelTitle);
        }

        [Fact]
        public async Task Service_DiabeteResultRequest_InvalidGender()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = new DateOnly(1990, 7, 14),
                Gender = (Genders)5,
                CommentaryList = new List<string>
                {
                    "La patiente signale des vertiges en se levant le matin."
                }
            };

            // ACT
            HttpResponseMessage result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);
            string content = await result.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)result.StatusCode} - {content}");
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Contains("Le type de genre est invalide.", content);
        }
    }
}
