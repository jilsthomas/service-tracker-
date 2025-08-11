using System.ComponentModel.DataAnnotations;

namespace HelpdeskModule.Models
{
    public class ServiceTracker
    {
        [Key]
        public int TicketID { get; set; }

        [Required]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Employee ID must be exactly 6 digits.")]
        public string EmployeeID { get; set; }

        public int CreatedByEmployeeID { get; set; }

        [Required]
        public ProblemType ProblemType { get; set; }

        [Required]
        public SubCategory SubCategory { get; set; }

        public string? Description { get; set; }

        public char Hold { get; set; }

        public char Resolved { get; set; }

        public DateTime SubmissionDate { get; set; }

        public DateTime? HoldDate { get; set; }

        public DateTime? ResolvedDate { get; set; }

        public byte[]? FileData { get; set; } // Replaced FilePath with FileData

        public string? FileName { get; set; } // To store the original file name

        [Required]
        public string EMP_NAME { get; set; }

        [Required]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters.")]
        public string PHONE { get; set; }

        public string? DEPARTMENT { get; set; }

        public string? BRANCH { get; set; }

        public string? MAILID { get; set; }

        public int? ResolvedByEmployeeID { get; set; } // New field for resolving person

        public string? ResolutionComment { get; set; } // New field for resolution comment
    }
}