using DiabetesAlgorithm.Engine.Dto;
using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Engine.Models;
using DiabetesAlgorithm.Engine.Service;
using DiabetesAlgorithm.Engine.Service.Interface;
using DiabetesAlgorithm.Engine.Service.Result;
using DiabetesAlgorithm.Ressource;
using DiabetesAlgorithmTest.FalseData;
using System;
using System.Collections.Generic;
using System.Text;

namespace DiabetesAlgorithmTest.Unitaire
{
    public class ExamServiceTest
    {
        private readonly List<ExamRequestModel> _examRequestList;
        private readonly IExamService _examService;
        private readonly ITestOutputHelper _output;

        public ExamServiceTest(ITestOutputHelper output)
        {
            _output = output;

            _examRequestList = ExamRequestFalseData.CreateExamRequestList();
            _examService = new ExamService();
        }

        [Fact]
        public void Service_RiskCalculation_MaleUnder30_3Triggers_InDanger()
        {
            // ARRANGE
            // [0] Male, 25 years old, 3 triggers (Fumeur, Poids, Cholestérol) -> InDanger
            ExamRequestModel model = _examRequestList[0];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleExactly30_3Triggers_Borderline()
        {
            // ARRANGE
            // [7] Male, exactly 30 years old today, 3 triggers (Fumeur, Poids, Cholestérol) -> Borderline
            ExamRequestModel model = _examRequestList[7];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.Borderline, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.Borderline, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_InvalidModel()
        {
            // ARRANGE
            // [0] Male, 25 years old, Gender removed -> invalid model
            ExamRequestModel model = _examRequestList[0];
            model.Gender = null;

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Errors[0].ErrorMessage}");
            Assert.Null(result.Data);
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleOver30_2Triggers_Borderline()
        {
            // ARRANGE
            // [1] Female, 45 years old, 2 triggers (Vertiges, Anormal) -> Borderline
            ExamRequestModel model = _examRequestList[1];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.Borderline, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.Borderline, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleUnder30_DuplicateTrigger_None()
        {
            // ARRANGE
            // [2] Male, 22 years old, 1 trigger (Fumeur written twice, counted once) -> None
            ExamRequestModel model = _examRequestList[2];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.None, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.None, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleUnder30_5Triggers_EarlyOnset()
        {
            // ARRANGE
            // [3] Male, 28 years old, 5 triggers (Fumeur, Poids, Taille, Cholestérol, Anticorps) -> EarlyOnset
            ExamRequestModel model = _examRequestList[3];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.EarlyOnset, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.EarlyOnset, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleUnder30_3Triggers_None()
        {
            // ARRANGE
            // [4] Female, 24 years old, 3 triggers (Fumeuse, Vertiges, Poids) -> None
            ExamRequestModel model = _examRequestList[4];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.None, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.None, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleUnder30_5Triggers_InDanger()
        {
            // ARRANGE
            // [5] Female, 27 years old, 5 triggers (Fumeuse, Poids, Cholestérol, Microalbumine, Anormal) -> InDanger
            ExamRequestModel model = _examRequestList[5];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleUnder30_7Triggers_EarlyOnset()
        {
            // ARRANGE
            // [6] Female, 19 years old, 7 triggers (Fumeuse, Poids, Taille, Cholestérol, Vertiges, Rechute, Anticorps) -> EarlyOnset
            ExamRequestModel model = _examRequestList[6];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.EarlyOnset, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.EarlyOnset, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleOver30_NoAccentCapitals_InDanger()
        {
            // ARRANGE
            // [8] Female, 52 years old, 6 triggers, written without accents and in capitals -> InDanger
            ExamRequestModel model = _examRequestList[8];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleOver30_8Triggers_EarlyOnset()
        {
            // ARRANGE
            // [9] Male, 67 years old, 8 triggers (Fumeur, Hémoglobine A1C, Microalbumine, Taille, Poids, Cholestérol, Vertiges, Anticorps) -> EarlyOnset
            ExamRequestModel model = _examRequestList[9];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.EarlyOnset, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.EarlyOnset, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleOver30_NoCommentary_None()
        {
            // ARRANGE
            // [10] Female, 40 years old, no commentary, 0 trigger -> None
            ExamRequestModel model = _examRequestList[10];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.None, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.None, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleUnder30_2Triggers_None()
        {
            // ARRANGE
            // [11] Male, 26 years old, 2 triggers (Fumeur, Vertiges) -> None
            ExamRequestModel model = _examRequestList[11];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.None, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.None, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleUnder30_4Triggers_InDanger()
        {
            // ARRANGE
            // [12] Male, 23 years old, 4 triggers (Fumeur, Poids, Taille, Anormal) -> InDanger
            ExamRequestModel model = _examRequestList[12];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleUnder30_4Triggers_InDanger()
        {
            // ARRANGE
            // [13] Female, 21 years old, 4 triggers (Fumeuse, Poids, Cholestérol, Vertiges) -> InDanger
            ExamRequestModel model = _examRequestList[13];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleUnder30_6Triggers_InDanger()
        {
            // ARRANGE
            // [14] Female, 29 years old, 6 triggers (Fumeuse, Poids, Taille, Cholestérol, Microalbumine, Rechute) -> InDanger
            ExamRequestModel model = _examRequestList[14];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.InDanger, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.InDanger, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_MaleOver30_1Trigger_None()
        {
            // ARRANGE
            // [15] Male, 35 years old, 1 trigger (Cholestérol) -> None
            ExamRequestModel model = _examRequestList[15];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.None, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.None, result.Data?.DangerLevelTitle);
        }

        [Fact]
        public void Service_RiskCalculation_FemaleOver30_5Triggers_Borderline()
        {
            // ARRANGE
            // [16] Female, 60 years old, 5 triggers (Hémoglobine A1C, Poids, Cholestérol, Vertiges, Anormal) -> Borderline
            ExamRequestModel model = _examRequestList[16];

            // ACT
            ServiceResult<ExamResultDto> result = _examService.RiskCalculation(model);

            // ASSERT
            _output.WriteLine($"{result.Data?.DangerLevelValue} - {result.Data?.DangerLevelTitle}");
            Assert.Empty(result.Errors);
            Assert.Equal(DangerLevel.Borderline, result.Data?.DangerLevelValue);
            Assert.Equal(DiabeteRessource.Borderline, result.Data?.DangerLevelTitle);
        }

    }
}
