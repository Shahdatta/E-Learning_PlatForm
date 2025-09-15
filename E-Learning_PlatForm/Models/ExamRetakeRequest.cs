namespace E_Learning_PlatForm.Models
{
    public class ExamRetakeRequest
    {
        public int Id { get; set; }

        public string StudentId { get; set; }
        public User Student { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public string Reason { get; set; }

        public Status Status { get; set; } // Pending, Approved, Rejected

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    }
}
