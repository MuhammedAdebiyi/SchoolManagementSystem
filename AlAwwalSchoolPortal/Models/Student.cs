using System;
using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string MiddleName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required, StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Range(1, 12)]
        [Display(Name = "Year")]
        public int Year { get; set; } // 1 - 12

        [Required, StringLength(100)]
        [Display(Name = "Guardian Name")]
        public string GuardianName { get; set; } = string.Empty;

        // GuardianWhatsapp will store E.164 style or local numbers — validate lightly
        [Required]
        [Phone]
        [Display(Name = "Guardian WhatsApp Number")]
        public string GuardianWhatsapp { get; set; } = string.Empty;

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        // Removed Email field per new requirement
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [Display(Name = "Applied On")]
        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

        public string? IdentityUserId { get; set; }
    }
}
