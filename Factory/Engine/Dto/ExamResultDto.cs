using Factory.Engine.Enums;

namespace Factory.Engine.Dto
{
    public class ExamResultDto
    {
        public DangerLevel DangerLevelValue { get; set; }
        public string DangerLevelTitle { get; set; } = string.Empty;
    }
}
