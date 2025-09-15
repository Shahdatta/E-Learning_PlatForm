using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class ExamDetailsDto
    {
        public string Title { get; set; }
        public ExamType Type { get; set; }
        public int DurationMinutes { get; set; }

        public List<QuestionWithAnswersDto> Questions { get; set; }
    }
}
