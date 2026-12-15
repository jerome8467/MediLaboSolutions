namespace Front.Engine.Dto
{
    public class PatientListDto
    {
        public List<PatientDto> Patients { get; set; } = new List<PatientDto>();
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }
}