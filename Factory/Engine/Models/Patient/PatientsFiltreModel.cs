using Factory.Engine.Enums;

namespace Factory.Engine.Models.Patient
{
    public class PatientsFiltreModel
    {
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Birthday { get; set; }
        public Genders? Gender { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
