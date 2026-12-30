using Patients.Database.Entity;
using Patients.Engine.Models;
using System.ComponentModel.DataAnnotations;

namespace PatientsTest.Unitaire
{
    public class PatientsFiltreModelTest
    {
        private List<string> TryValidatePatientsFiltre(PatientsFiltreModel model)
        {
            ValidationContext context = new ValidationContext(model);
            List<ValidationResult> result = new List<ValidationResult>();
            Validator.TryValidateObject(model, context, result, true);

            List<string> memberNames = new List<string>();
            foreach (ValidationResult error in result)
            {
                foreach (string memberName in error.MemberNames)
                {
                    memberNames.Add(memberName);
                }
            }
            return memberNames;
        }

        [Fact]
        public void PatientsFiltre_with_NoFilter()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel();

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_AllValid()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                Page = 2,
                PageSize = 100,
                FirstName = "Camille",
                LastName = "Laurent",
                Birthday = new DateOnly(1992, 4, 15),
                Gender = Genders.Female,
                Street = "12 Rue des Lilas",
                PostalCode = "75011",
                City = "Paris",
                PhoneNumber = "+33 6 12 34 56 78"
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_PageZero()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                Page = 0
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("Page", result);
            Assert.DoesNotContain("PageSize", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_PageSizeZero()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                PageSize = 0
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.DoesNotContain("Page", result);
            Assert.Contains("PageSize", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_PageSizeTooHigh()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                PageSize = 101
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.DoesNotContain("Page", result);
            Assert.Contains("PageSize", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_FirstNameTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                FirstName = new string('a', 101)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("FirstName", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_LastNameTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                LastName = new string('a', 101)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("LastName", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_GenderNotValid()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                Gender = (Genders)5
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("Gender", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_StreetTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                Street = new string('a', 256)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("Street", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_PostalCodeTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                PostalCode = new string('1', 11)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("PostalCode", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_CityTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                City = new string('a', 101)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("City", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void PatientsFiltre_with_PhoneNumberTooLong()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel
            {
                PhoneNumber = new string('1', 31)
            };

            // ACT
            List<string> result = TryValidatePatientsFiltre(model);

            // ASSERT
            Assert.Contains("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }
    }
}