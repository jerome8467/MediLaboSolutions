using Factory.Engine.Enums;

namespace Factory.Engine.Dto.Patient
{

    /// <summary>
    /// IN: patient received from Patients.
    /// OUT: file of the Organisateur (profile only), sent to the Front.
    /// </summary>
    public class PatientDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly Birthday { get; set; }
        public GenderDetails Gender { get; set; } = new GenderDetails();
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }

        public class GenderDetails
        {
            public Genders GenderValue { get; set; }
            public string GenderTitle { get; set; } = string.Empty;
        }
    }
}
