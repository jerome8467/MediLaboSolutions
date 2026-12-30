namespace Factory.Engine.Dto.Patient
{

    /// <summary>
    /// IN: paginated list received from Patients.
    /// OUT: list of patients with the totals, sent to the Front.
    /// </summary>
    public class PatientsListDto
    {
        public List<PatientItem> Patients { get; set; } = new List<PatientItem>();
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public class PatientItem
        {
            public int Id { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public DateOnly Birthday { get; set; }
            public PatientDto.GenderDetails Gender { get; set; } = new PatientDto.GenderDetails();
            public string? Street { get; set; }
            public string? PostalCode { get; set; }
            public string? City { get; set; }
            public string? PhoneNumber { get; set; }

        }
    }
}