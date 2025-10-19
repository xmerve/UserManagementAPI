using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace UserManagementAPI.Validation
{
    /// <summary>
    /// Custom validation attribute for phone number format
    /// </summary>
    public class PhoneNumberValidationAttribute : ValidationAttribute
    {
        private static readonly Regex PhoneRegex = new(@"^[\+]?[1-9][\d]{0,15}$|^[\+]?[(]?[\d\s\-\(\)]{10,}$", RegexOptions.Compiled);

        /// <summary>
        /// Determines whether the specified value is valid
        /// </summary>
        /// <param name="value">The value to validate</param>
        /// <returns>True if the value is valid, false otherwise</returns>
        public override bool IsValid(object? value)
        {
            if (value is null || string.IsNullOrEmpty(value.ToString()))
                return true; // Optional field

            if (value is not string phoneNumber)
                return false;

            // Remove all non-digit characters except + for validation
            var cleanedPhone = phoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            // Check if it's a valid phone number format
            return PhoneRegex.IsMatch(phoneNumber) && cleanedPhone.Length >= 10 && cleanedPhone.Length <= 15;
        }

        /// <summary>
        /// Formats the error message for validation failures
        /// </summary>
        /// <param name="name">The name of the field being validated</param>
        /// <returns>Formatted error message</returns>
        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be a valid phone number (10-15 digits, may include +, spaces, hyphens, and parentheses)";
        }
    }
}
