using Factory.Engine.Enums;

namespace Factory.Engine.Models.Patient
{

    /// <summary>
    /// Search criteria and pagination received from the Front. All are optional: only the criteria received are sent to Patients.
    /// </summary>
    public class PatientsFiltreModel
    {
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Birthday { get; set; }
        public Genders? Gender { get; set; }
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
