using Patients.Database.Entity;
using Patients.Engine.Models;
using System.ComponentModel.DataAnnotations;

namespace PatientsTest.Unitaire
{
    public class PatientModelTest
    {
        private string FirstNameOk = "Camille";
        private string LastNameOk = "Laurent";
        private DateOnly BirthdayOk = new DateOnly(1992, 4, 15);
        private Genders GenderOk = Genders.Female;
        private string AddressOk = "12 Rue des Lilas, 75011 Paris";
        private string PhoneNumberOk = "+33 6 12 34 56 78";

        private List<string> TryValidatePatient(PatientModel model)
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
        public void Patient_with_AllEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "",
                LastName = "",
                Birthday = null,
                Gender = null,
                Address = null,
                PhoneNumber = null
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.Contains("FirstName", result);
            Assert.Contains("LastName", result);
            Assert.Contains("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(4, result.Count);
        }

        [Fact]
        public void Patient_with_AllValid()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void Patient_with_OptionalFieldsEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = null,
                PhoneNumber = null
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void Patient_with_FirstNameEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = "",
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.Contains("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_FirstNameTooLong()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = new string('a', 101),
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.Contains("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_LastNameEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = "",
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.Contains("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_LastNameTooLong()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = new string('a', 101),
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.Contains("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_BirthdayEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = null,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.Contains("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_BirthdayInFuture()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = DateOnly.FromDateTime(DateTime.Today).AddDays(1),
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.Contains("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_BirthdayIsNow()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = DateOnly.FromDateTime(DateTime.Today),
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("Birthday", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void Patient_with_GenderEmpty()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = null,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_GenderNotValid()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = (Genders)5,
                Address = AddressOk,
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_AddressTooLong()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = new string('a', 256),
                PhoneNumber = PhoneNumberOk
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.Contains("Address", result);
            Assert.DoesNotContain("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Patient_with_PhoneNumberTooLong()
        {
            // ARRANGE
            PatientModel model = new PatientModel
            {
                FirstName = FirstNameOk,
                LastName = LastNameOk,
                Birthday = BirthdayOk,
                Gender = GenderOk,
                Address = AddressOk,
                PhoneNumber = new string('1', 31)
            };

            // ACT
            List<string> result = TryValidatePatient(model);

            // ASSERT
            Assert.DoesNotContain("FirstName", result);
            Assert.DoesNotContain("LastName", result);
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.DoesNotContain("Address", result);
            Assert.Contains("PhoneNumber", result);
            Assert.Equal(1, result?.Count);
        }
    }
}