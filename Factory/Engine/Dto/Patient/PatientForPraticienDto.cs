using Factory.Engine.Dto.Historic;
using Factory.Engine.Enums;

namespace Factory.Engine.Dto.Patient
{

    /// <summary>
    /// OUT: file of the Praticien (profile, notes and diabetes risk), sent to the Front.
    /// If the notes or the risk are unavailable, their error message is filled instead.
    /// </summary>
    public class PatientForPraticienDto : PatientDto
    {
        public List<NoteDto>? Historics {  get; set; }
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
