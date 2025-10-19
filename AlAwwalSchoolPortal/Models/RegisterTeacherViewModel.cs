using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class RegisterTeacherViewModel
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string WhatsAppNumber { get; set; } = string.Empty;

        // Optional: temporary password (can be auto-generated)
        public string? TempPassword { get; set; }
    }
}
