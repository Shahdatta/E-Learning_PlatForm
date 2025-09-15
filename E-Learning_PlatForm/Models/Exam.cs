using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Learning_PlatForm.Models
{
    public enum ExamType { Quiz, Midterm, Final}
    public class Exam
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public ExamType Type { get; set; } // Quiz, Midterm, Final

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int DurationMinutes { get; set; }

     

        public int SessionId { get; set; } // مرتبط بجلسة وليس "Lesson" بما إننا غيرنا الاسم

        public bool IsPublished { get; set; }
      

        // 🔗 العلاقة مع الكورس
      

        // 🔗 العلاقة مع الجلسة
        [ForeignKey("SessionId")]
        public Session? Session { get; set; }

        // 🔗 الأسئلة المرتبطة بالامتحان
        public ICollection<Question> Questions { get; set; }
    }
}
