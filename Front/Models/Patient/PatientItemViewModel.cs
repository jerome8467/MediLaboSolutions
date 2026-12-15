namespace Front.Models.Patient
{
    public class PatientItemViewModel
    {
        public int Id { get; set; }
        public string Initials { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Birthday { get; set; } = string.Empty;
        public int Age { get; set; }
        public string GenderTitle { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}