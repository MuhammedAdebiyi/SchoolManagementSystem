using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class StudentLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        [Required]
        [Display(Name = "WhatsApp Number")]
        public required string WhatsAppNumber { get; set; }
    }
}
