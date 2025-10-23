namespace AlAwwalSchoolPortal.Models
{
    public class SchoolSetting
    {
        public int Id { get; set; }
        public string Session { get; set; } = string.Empty;
        public string Term { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
