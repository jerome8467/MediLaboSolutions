using Front.Engine.Enums;

namespace Front.Models.Patient
{
    public class PatientsFiltreViewModel
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public DateOnly? Birthday { get; set; }
        public Genders? Gender { get; set; }
    }
}