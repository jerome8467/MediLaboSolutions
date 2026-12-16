using Factory.Engine.Dto.Historic;
using Factory.Engine.Enums;

namespace Factory.Engine.Dto.Patient
{

    // OUT : patient file for Praticien (patient + notes + diabetes risk), sent to the Front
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
