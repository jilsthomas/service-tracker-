using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;
using BCrypt.Net;

namespace HelpdeskModule.Models
{
    [Table("Employees_registration")]
    public class EmployeeRegistration
    {
        [Key]
        [Required(ErrorMessage = "Employee ID is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Employee ID must be exactly 6 digits.")]
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain only letters and spaces.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        public string Role { get; set; } = "Helpdesk";

        public void HashPassword()
        {
            if (!string.IsNullOrEmpty(Password))
            {
                Password = BCrypt.Net.BCrypt.HashPassword(Password);
            }
        }

        public bool VerifyPassword(string providedPassword)
        {
            if (string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(providedPassword))
                return false;

            return BCrypt.Net.BCrypt.Verify(providedPassword, Password);
        }
    }
}