using System.ComponentModel.DataAnnotations;

namespace HelpdeskModule.Models
{
    public class EmpMaster
    {
        [Key]
        [StringLength(6)]
        public string EMP_CODE { get; set; }

        [Required]
        [StringLength(100)]
        public string EMP_NAME { get; set; }

        [Required]
        [StringLength(255)]
        public string EMP_PASS { get; set; }

        [StringLength(50)]
        public string? EMP_TYPE { get; set; }

        [StringLength(30)]
        public string? GENDER { get; set; }

        [StringLength(20)]
        public string? MARITAL_STATUS { get; set; }

        [StringLength(6)]
        public string? PINCODE { get; set; }

        [StringLength(100)]
        public string? FATHER_NAME { get; set; }

        [StringLength(500)]
        public string? ADDRESS { get; set; }

        public DateTime? JOIN_DATE { get; set; }

        [StringLength(100)]
        public string? POST { get; set; }

        [StringLength(100)]
        public string? GRADE { get; set; }

        [StringLength(100)]
        public string? CATEGORY { get; set; }

        [StringLength(100)]
        public string? DEPARTMENT { get; set; }

        public int? BRANCH_ID { get; set; }

        [StringLength(100)]
        public string? BRANCH { get; set; }

        [StringLength(100)]
        public string? BRANCH_DISTRICT { get; set; }

        public int? AREA_ID { get; set; }

        [StringLength(100)]
        public string? AREA_NAME { get; set; }

        [StringLength(20)]
        public string? REGION { get; set; }

        public int? STATE_ID { get; set; }

        [StringLength(100)]
        public string? STATE { get; set; }

        [StringLength(20)]
        public string? STATUS { get; set; }

        [StringLength(200)]
        public string? POS_POC { get; set; }

        [StringLength(100)]
        public string? LOCALBODY_NAME { get; set; }

        [StringLength(15)]
        public string? PHONE { get; set; }

        [StringLength(100)]
        public string? QUALIFICATION { get; set; }

        [StringLength(100)]
        public string? EXPERIENCE { get; set; }

        [StringLength(100)]
        public string? MAILID { get; set; }

        [StringLength(100)]
        public string? NATIVE_STATE { get; set; }

        public DateTime? RESIGN_ENTER_DT { get; set; }

        public DateTime? RELIEVING_DATE { get; set; }

        public DateTime? DISCONTINUE_DATE { get; set; }

        [Required]
        [StringLength(50)]
        public string EMP_ROLE { get; set; }
    }
}