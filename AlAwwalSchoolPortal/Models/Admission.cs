using System;
using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class Admission
    {
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public string ClassAppliedFor { get; set; } = string.Empty;

        public DateTime DateApplied { get; set; } = DateTime.UtcNow;

        public bool IsApproved { get; set; } = false; // ✅ fix: add this
    }
}
