using Factory.Engine.Enums;

namespace Factory.Engine.Dto.DiabetesAlgorithm
{

    // IN : risk result from MicroService DiabetesAlgorithm
    public class ExamResultDto
    {
        public DangerLevel DangerLevelValue { get; set; }
        public string DangerLevelTitle { get; set; } = string.Empty;
    }
}
