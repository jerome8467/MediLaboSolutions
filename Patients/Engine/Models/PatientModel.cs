using Patients.Database.Entity;
using Patients.Ressource;
using Patients.Attribute;
using System.ComponentModel.DataAnnotations;

namespace Patients.Engine.Models
{

    /// <summary>
    /// Patient information received to create or update a patient.
    /// </summary>
    public class PatientModel
    {
        [Required(ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "FirstNameRequired")]
        [MaxLength(100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "FirstNameMaxLength")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "LastNameRequired")]
        [MaxLength(100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "LastNameMaxLength")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "BirthdayRequired")]
        [BirthdayValid]
        public DateOnly? Birthday { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "GenderRequired")]
        [EnumDataType(typeof(Genders), ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "GenderTypeInvalid")]
        public Genders? Gender { get; set; }

        [MaxLength(255, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "AddressMaxLength")]
        public string? Address { get; set; }

        [MaxLength(30, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "PhoneNumberMaxLength")]
        public string? PhoneNumber { get; set; }
    }
}
