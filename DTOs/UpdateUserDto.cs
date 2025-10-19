using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Validation;

namespace UserManagementAPI.DTOs
{
    /// <summary>
    /// Data transfer object for updating an existing user
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// User's first name
        /// </summary>
        [StringLength(50, MinimumLength = 1, ErrorMessage = "First name must be between 1 and 50 characters")]
        [NameValidation(ErrorMessage = "First name contains invalid characters")]
        public string? FirstName { get; set; }

        /// <summary>
        /// User's last name
        /// </summary>
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Last name must be between 1 and 50 characters")]
        [NameValidation(ErrorMessage = "Last name contains invalid characters")]
        public string? LastName { get; set; }

        /// <summary>
        /// User's email address
        /// </summary>
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string? Email { get; set; }

        /// <summary>
        /// User's department
        /// </summary>
        [AllowedDepartments(ErrorMessage = "Department must be from the allowed list")]
        public string? Department { get; set; }

        /// <summary>
        /// User's job title
        /// </summary>
        [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
        public string? JobTitle { get; set; }

        /// <summary>
        /// User's phone number
        /// </summary>
        [PhoneNumberValidation(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Whether the user is active
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
