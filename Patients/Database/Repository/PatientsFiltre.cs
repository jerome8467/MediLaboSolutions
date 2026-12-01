using Patients.Database.Entity;
using Patients.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Patients.Database.Repository
{
    public class PatientsFiltre
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Birthday { get; set; }
        public Genders? Gender { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
