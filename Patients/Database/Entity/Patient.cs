using System.ComponentModel.DataAnnotations;

namespace Patients.Database.Entity
{

    /// <summary>
    /// Patient table of the database. The MaxLength attributes set the size of the columns.
    /// </summary>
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
        public string? Street { get; set; }

        [MaxLength(10)]
        public string? PostalCode { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

    }
}
