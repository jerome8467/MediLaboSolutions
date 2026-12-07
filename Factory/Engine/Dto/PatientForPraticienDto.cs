using System.Text.Json;

namespace Factory.Engine.Dto
{
    public class PatientForPraticienDto : PatientDto
    {
        public List<JsonElement>? Historics {  get; set; }
        public string DiabeteResult { get; set; } = string.Empty;
    }
}
