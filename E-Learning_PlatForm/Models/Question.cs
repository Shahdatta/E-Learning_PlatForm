namespace E_Learning_PlatForm.Models
{
    public enum QuestionType { MCQ, TrueFalse,MultipleChoice }
    public class Question
    {
        public int Id { get; set; }

        public string Text { get; set; } // نص السؤال

        public QuestionType Type { get; set; } // "MCQ", "TrueFalse", "ShortAnswer", ...

        public int ExamId { get; set; } // تابع لأي امتحان

        public int Score { get; set; } // الدرجة المخصصة للسؤال

        public Exam Exam { get; set; }

        public ICollection<Answer> Answers { get; set; } // لو السؤال MCQ

      
    }

}
