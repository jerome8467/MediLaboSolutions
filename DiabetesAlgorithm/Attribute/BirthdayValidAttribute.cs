using DiabetesAlgorithm.Ressource;
using System.ComponentModel.DataAnnotations;

namespace DiabetesAlgorithm.Attribute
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
                    return new ValidationResult(DiabeteRessource.BirthdayInFuture, memberNames);
            }

            return ValidationResult.Success;
        }
    }
}