using Front.Engine.Dto.Historic;
using Front.Engine.Enums;

namespace Front.Engine.Dto.Patient
{

    /// <summary>
    /// Details of a patient for the Praticien: the profile, the notes and the diabetes risk.
    /// If the notes or the risk are unavailable, their error message is filled instead.
    /// </summary>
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