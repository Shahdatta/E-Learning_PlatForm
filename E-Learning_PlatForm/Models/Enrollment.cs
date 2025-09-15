namespace E_Learning_PlatForm.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public string StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true; // في حالة إننا عايزين نعمل Unenroll لاحقًا

        public User Student { get; set; }

        public Course Course { get; set; }
    }
}
