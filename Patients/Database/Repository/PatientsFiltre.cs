using Patients.Database.Entity;
using Patients.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Patients.Database.Repository
{

    /// <summary>
    /// Search criteria used by the repository, without validation or pagination. A null criterion is not applied.
    /// </summary>
    public class PatientsFiltre
    {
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
