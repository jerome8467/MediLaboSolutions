namespace Factory.Engine.Dto.Patient
{

    // IN : list response from MicroService Patients (GetByList)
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
            public string? Address { get; set; }
            public string? PhoneNumber { get; set; }

            public string Initials { get; set; } = string.Empty;
            public int Age { get; set; }
        }
    }
}