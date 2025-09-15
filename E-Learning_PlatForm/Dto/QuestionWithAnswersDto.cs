using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class QuestionWithAnswersDto
    {
        public string Question { get; set; }
        public QuestionType QuestionType { get; set; }
        public int Score { get; set; }
        public List<string> Answers { get; set; }
    }
}
