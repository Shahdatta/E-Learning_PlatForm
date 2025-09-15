namespace E_Learning_PlatForm.Models
{
    public class StudentAnswer
    {
        public int Id { get; set; }

        public string StudentId { get; set; }

        public int QuestionId { get; set; }

        public string AnswerText { get; set; } // إجابة الطالب

        public bool? IsCorrect { get; set; } // اتصححت ولا لأ

        public double? Score { get; set; } // الدرجة على السؤال

        public DateTime SubmittedAt { get; set; }

        public Question Question { get; set; }

        public User Student { get; set; }
    }

}
