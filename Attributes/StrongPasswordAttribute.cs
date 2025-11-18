using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace E_commerce.Attributes;
public class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var password = value as string;

        if (string.IsNullOrWhiteSpace(password))
            return new ValidationResult("Password is required.");

        if (password.Length < 6)
            return new ValidationResult("Password must be at least 6 characters long.");

        if (!Regex.IsMatch(password, "[A-Z]"))
            return new ValidationResult("Password must contain at least one uppercase letter.");

        if (!Regex.IsMatch(password, "[a-z]"))
            return new ValidationResult("Password must contain at least one lowercase letter.");

        if (!Regex.IsMatch(password, @"\d"))
            return new ValidationResult("Password must contain at least one number.");

        if (!Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
            return new ValidationResult("Password must contain at least one non-alphanumeric character.");

        return ValidationResult.Success;
    }
}

