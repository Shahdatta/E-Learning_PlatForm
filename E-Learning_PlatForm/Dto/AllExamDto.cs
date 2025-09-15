using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class AllExamDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public ExamType Type { get; set; } 

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int DurationMinutes { get; set; }
      
        public bool IsPublished { get; set; }

        public int NumberOfQuestion {  get; set; }

        public int ExamScore { get; set; }
    }
}
