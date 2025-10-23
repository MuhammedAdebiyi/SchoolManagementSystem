namespace AlAwwalSchoolPortal.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int pendingAdmissions { get; set; }   
        public decimal TotalFeesCollected { get; set; }
        public double AttendanceToday { get; set; }
    }
    
}
