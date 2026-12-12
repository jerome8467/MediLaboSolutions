using Patients.Database.Entity;
using Patients.Engine.Models;

namespace PatientsTest.Integration.Outils
{
    public static class CreateModel
    {
        public static PatientModel NewValidPatientModel(string lastName)
        {
            return new PatientModel
            {
                FirstName = "Julie",
                LastName = lastName,
                Birthday = new DateOnly(1990, 5, 14),
                Gender = Genders.Female,
                Address = "5 Rue des Lilas, 69003 Lyon",
                PhoneNumber = "+33 6 12 34 56 78"
            };
        }
    }
}