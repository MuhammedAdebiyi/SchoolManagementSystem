using System;
using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsPresent { get; set; } // ✅ fix: add this
    }
}
