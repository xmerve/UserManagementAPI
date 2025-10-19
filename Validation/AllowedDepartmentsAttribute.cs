using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Validation
{
    /// <summary>
    /// Custom validation attribute to ensure department is from allowed list
    /// </summary>
    public class AllowedDepartmentsAttribute : ValidationAttribute
    {
        private static readonly string[] AllowedDepartments = 
        {
            "IT", "HR", "Finance", "Marketing", "Sales", "Operations", "QA", "Support", "Management"
        };

        /// <summary>
        /// Determines whether the specified value is valid
        /// </summary>
        /// <param name="value">The value to validate</param>
        /// <returns>True if the value is valid, false otherwise</returns>
        public override bool IsValid(object? value)
        {
            if (value is not string department)
                return false;

            return AllowedDepartments.Contains(department, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Formats the error message for validation failures
        /// </summary>
        /// <param name="name">The name of the field being validated</param>
        /// <returns>Formatted error message</returns>
        public override string FormatErrorMessage(string name)
        {
            var allowedList = string.Join(", ", AllowedDepartments);
            return $"{name} must be one of the following: {allowedList}";
        }
    }
}
