using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace UserManagementAPI.Validation
{
    /// <summary>
    /// Custom validation attribute for name fields (first name, last name)
    /// </summary>
    public class NameValidationAttribute : ValidationAttribute
    {
        private static readonly Regex NameRegex = new(@"^[a-zA-Z\s\-'\.]+$", RegexOptions.Compiled);

        /// <summary>
        /// Determines whether the specified value is valid
        /// </summary>
        /// <param name="value">The value to validate</param>
        /// <returns>True if the value is valid, false otherwise</returns>
        public override bool IsValid(object? value)
        {
            if (value is not string name)
                return false;

            // Check if name is empty or contains only whitespace
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // Check if name contains only valid characters
            if (!NameRegex.IsMatch(name))
                return false;

            // Check if name has at least one letter
            if (!name.Any(char.IsLetter))
                return false;

            return true;
        }

        /// <summary>
        /// Formats the error message for validation failures
        /// </summary>
        /// <param name="name">The name of the field being validated</param>
        /// <returns>Formatted error message</returns>
        public override string FormatErrorMessage(string name)
        {
            return $"{name} must contain only letters, spaces, hyphens, apostrophes, and periods, and must have at least one letter";
        }
    }
}
