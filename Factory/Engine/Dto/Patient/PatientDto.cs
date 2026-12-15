using Factory.Engine.Enums;

namespace Factory.Engine.Dto.Patient
{

    // IN : patient from MicroService Patients
    // OUT : patient only file for Organisateur, sent to the Front
    public class PatientDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly Birthday { get; set; }
        public GenderDetails Gender { get; set; } = new GenderDetails();
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        public class GenderDetails
        {
            public Genders GenderValue { get; set; }
            public string GenderTitle { get; set; } = string.Empty;
        }
    }
}
