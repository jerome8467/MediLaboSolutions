using Front.Engine.Enums;

namespace Front.Engine.Dto.Patient
{

    /// <summary>
    /// Patient sent by Factory. The gender contains its value and its display title.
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