using Patients.Database.Entity;
using Patients.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Patients.Engine.Models
{

    /// <summary>
    /// Search criteria and pagination of the patient list, with their default values and limits.
    /// Only the search criteria are converted into the PatientsFiltre of the repository.
    /// </summary>
    public class PatientsFiltreModel
    {
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "PageRange")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "PageSizeRange")]
        public int PageSize { get; set; } = 50;

        [MaxLength(100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "FirstNameMaxLength")]
        public string? FirstName { get; set; }

        [MaxLength(100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "LastNameMaxLength")]
        public string? LastName { get; set; }

        public DateOnly? Birthday { get; set; }

        [EnumDataType(typeof(Genders), ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "GenderTypeInvalid")]
        public Genders? Gender { get; set; }

        [MaxLength(255, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "StreetMaxLength")]
        public string? Street { get; set; }

        [MaxLength(10, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "PostalCodeMaxLength")]
        public string? PostalCode { get; set; }

        [MaxLength(100, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "CityMaxLength")]
        public string? City { get; set; }

        [MaxLength(30, ErrorMessageResourceType = typeof(PatientRessource),
            ErrorMessageResourceName = "PhoneNumberMaxLength")]
        public string? PhoneNumber { get; set; }
    }
}
