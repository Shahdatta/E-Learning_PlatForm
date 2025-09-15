namespace E_Learning_PlatForm.Models
{
    public class StudentExamResult
    {
        public int Id { get; set; }

        public string StudentId { get; set; }

        public int ExamId { get; set; }

        public double TotalScore { get; set; } // الدرجة النهائية

        public double MaxScore { get; set; } // الدرجة الكاملة للامتحان

        public DateTime SubmittedAt { get; set; }

        public Exam Exam { get; set; }

        public User Student { get; set; }
    }

}
