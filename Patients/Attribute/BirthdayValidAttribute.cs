using System.ComponentModel.DataAnnotations;

namespace Patients.Ressource.Attribute
{
    public class BirthdayValidAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string[] memberNames = new[] { validationContext.MemberName ?? string.Empty };

            if (value is DateOnly birthday)
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);

                if (birthday > today)
                    return new ValidationResult(PatientRessource.BirthdayInFuture, memberNames);
            }

            return ValidationResult.Success;
        }
    }
}