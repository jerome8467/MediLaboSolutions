using Front.Engine.Dto.Historic;
using Front.Engine.Enums;

namespace Front.Engine.Dto.Patient
{
    public class PatientForPraticienDto : PatientDto
    {
        public List<NoteDto>? Historics { get; set; }
        public string? HistoricsError { get; set; }

        public DiabeteDetails? DiabeteResult { get; set; }
        public string? DiabeteResultError { get; set; }

        public class DiabeteDetails
        {
            public DangerLevel DangerLevelValue { get; set; }
            public string DangerLevelTitle { get; set; } = string.Empty;
        }
    }
}