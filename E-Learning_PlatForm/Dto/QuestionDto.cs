using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class QuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public QuestionType Type { get; set; }
        public int Score { get; set; }
    }
}
