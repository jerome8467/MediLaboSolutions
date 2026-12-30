using Patients.Database.Entity;

namespace Patients.Engine.Dto
{

    /// <summary>
    /// Patient returned by the API. The gender contains its value (Female or Male) and its display title.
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
