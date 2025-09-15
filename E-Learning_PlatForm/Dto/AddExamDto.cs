using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class AddExamDto
    {
       
        public string Title { get; set; }

        public ExamType Type { get; set; } // Quiz, Midterm, Final

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int DurationMinutes { get; set; }
     
    }
}
