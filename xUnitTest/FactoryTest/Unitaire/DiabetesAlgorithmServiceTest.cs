using Factory.Engine.Dto.DiabetesAlgorithm;
using Factory.Engine.Enums;
using Factory.Engine.Models;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using FactoryTest.FalseService.DiabetesAlgorithm;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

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

            _diabetesAlgorithmService = new DiabetesAlgorithmService(httpClient, logger, new ErrorService(), NullLogger<DiabetesAlgorithmService>.Instance);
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
            ServiceResult<ExamResultDto> result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);

            // ASSERT
            ExamResultDto? exam = result.Data;
            _output.WriteLine($"{exam?.DangerLevelValue} - {exam?.DangerLevelTitle}");
            Assert.Null(result.Errors);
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
            ServiceResult<ExamResultDto> result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);

            // ASSERT
            ExamResultDto? exam = result.Data;
            _output.WriteLine($"{exam?.DangerLevelValue} - {exam?.DangerLevelTitle}");
            Assert.Null(result.Errors);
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
            ServiceResult<ExamResultDto> result = await _diabetesAlgorithmService.DiabeteResultRequest(model, _token);

            // ASSERT
            _output.WriteLine($"{result.StatusCode} - {result.Errors?[0].Field} - {result.Errors?[0].Message}");
            Assert.Null(result.Data);
            Assert.Equal(400, result.StatusCode);
            Assert.NotNull(result.Errors);
            Assert.Equal("Gender", result.Errors![0].Field);
            Assert.Equal("Le type de genre est invalide.", result.Errors[0].Message);
        }
    }
}
