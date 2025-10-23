using System;
using System.ComponentModel.DataAnnotations;

namespace AlAwwalSchoolPortal.Models
{
    public class Fee
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public string Term { get; set; } = string.Empty; // e.g. "First Term", "Second Term"

        [Required]
        public decimal AmountDue { get; set; } // total expected

        [Required]
        public decimal AmountPaid { get; set; } // 💰 fix: add this

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
