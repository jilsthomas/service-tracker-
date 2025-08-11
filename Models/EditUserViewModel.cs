using System.ComponentModel.DataAnnotations;

namespace HelpdeskModule.Models
{
    public class EditUserViewModel
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Employee ID must be exactly 6 digits.")]
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain only letters and spaces.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        public string Role { get; set; } = "Helpdesk";
    }
}