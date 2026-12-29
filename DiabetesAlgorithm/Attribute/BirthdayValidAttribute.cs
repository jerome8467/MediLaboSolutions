using DiabetesAlgorithm.Ressource;
using System.ComponentModel.DataAnnotations;

namespace DiabetesAlgorithm.Attribute
{

    /// <summary>
    /// Validation attribute for the birthday: the date cannot be in the future.
    /// </summary>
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