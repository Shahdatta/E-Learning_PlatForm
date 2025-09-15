namespace E_Learning_PlatForm.Models
{
    public class ExamAttempt
    {
        public int Id { get; set; }

        public string StudentId { get; set; }
        public User Student { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public int AttemptNumber { get; set; } // المحاولة رقم كام

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public bool IsSubmitted { get; set; } = false;

        public bool IsPassed { get; set; } = false;

        public double? Score { get; set; } // ممكن نخزنها لو حبيتي هنا

        public ICollection<StudentAnswer> Answers { get; set; } // لو عايزة تربطيه بالإجابات

        public StudentExamResult Result { get; set; } // لو كل محاولة لها نتيجة
    }
}
