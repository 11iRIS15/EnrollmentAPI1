namespace EnrollmentAPI1.Models
{
    public class Course
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; }
        public int Units { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
