using Factory.Engine.Enums;

namespace Factory.Engine.Models.Patient
{

    /// <summary>
    /// Patient information received from the Front, sent as is to Patients, which validates it.
    /// </summary>
    public class PatientModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly? Birthday { get; set; }
        public Genders? Gender { get; set; }
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
