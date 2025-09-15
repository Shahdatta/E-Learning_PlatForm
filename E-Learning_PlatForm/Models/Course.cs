using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Learning_PlatForm.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string CourseCode { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string TeacherId { get; set; }

        public int NumberOfSubscribers { get; set; }
        public GradeLevel Grade { get; set; }
        public EducationalStage Stage { get; set; }

        public bool IsActivated { get; set; }

        public string? ImagePath { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }

        [ForeignKey("TeacherId")]
        public User Teacher { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }

        public ICollection<Session> Sessions { get; set; } 

        public ICollection<Video> Videos { get; set; } 

        public ICollection<Attachment> Attachments { get; set; } 

        public ICollection<Exam> Exams { get; set; }
        public ICollection<EnrollmentRequest> EnrollmentRequests { get; set; }

    }
}
