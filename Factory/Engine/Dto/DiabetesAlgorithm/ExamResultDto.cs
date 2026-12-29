using Factory.Engine.Enums;

namespace Factory.Engine.Dto.DiabetesAlgorithm
{

    /// <summary>
    /// IN: risk result received from DiabetesAlgorithm.
    /// </summary>
    public class ExamResultDto
    {
        public DangerLevel DangerLevelValue { get; set; }
        public string DangerLevelTitle { get; set; } = string.Empty;
    }
}
