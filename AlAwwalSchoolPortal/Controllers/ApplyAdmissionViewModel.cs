using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class ApplyAdmissionViewModel
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string MiddleName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Guardian Name")]
        public string GuardianName { get; set; } = string.Empty;

        [Required, Phone]
        [Display(Name = "Guardian WhatsApp Number")]
        public string GuardianWhatsapp { get; set; } = string.Empty;

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Year")]
        public int Year { get; set; }

        // For the dropdown
        public List<SelectListItem> Years { get; set; } = new List<SelectListItem>();
    }
}
