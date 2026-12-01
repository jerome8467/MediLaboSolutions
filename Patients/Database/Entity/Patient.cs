using System.ComponentModel.DataAnnotations;

namespace Patients.Database.Entity
{
    public class Patient
    {

        public int Id { get; set; }

        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public DateOnly Birthday { get; set; }
        public Genders Gender { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

    }
}
