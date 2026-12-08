using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Users.Ressource;

namespace Users.Attribute
{
    public class PasswordValidAttribute : ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? password = value as string;
            string[] memberNames = new[] { validationContext.MemberName ?? string.Empty };

            if (string.IsNullOrEmpty(password))
                return new ValidationResult(UserRessource.PasswordRequired,memberNames);

            if (password.Length < 8)
                return new ValidationResult(UserRessource.PasswordTooShort, memberNames);

            if (!Regex.IsMatch(password, @"[A-Z]"))
                return new ValidationResult(UserRessource.PasswordMissingUppercase, memberNames);

            if (!Regex.IsMatch(password, @"\d"))
                return new ValidationResult(UserRessource.PasswordMissingDigit, memberNames);

            if (!Regex.IsMatch(password, @"[^a-zA-Z\d]"))
                return new ValidationResult(UserRessource.PasswordMissingSymbol, memberNames);
            return ValidationResult.Success;

        }

    }
}
