using DiabetesAlgorithm.Engine.Enums;

namespace DiabetesAlgorithm.Engine.Dto
{

    /// <summary>
    /// Result of the risk calculation: the risk level and its display title.
    /// </summary>
    public class ExamResultDto
    {
        public DangerLevel DangerLevelValue { get; set; }
        public string DangerLevelTitle { get; set; } = string.Empty;
    }
}
