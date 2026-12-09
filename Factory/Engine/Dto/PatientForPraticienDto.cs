using Factory.Engine.Enums;

namespace Factory.Engine.Dto
{
    public class PatientForPraticienDto : PatientDto
    {
        public List<NoteDto>? Historics {  get; set; }
        public DiabeteDetails DiabeteResult { get; set; } = new DiabeteDetails();

        public class DiabeteDetails
        {
            public DangerLevel DangerLevelValue { get; set; }
            public string DangerLevelTitle { get; set; } = string.Empty;
        }
    }
}
