namespace E_Learning_PlatForm.Dto
{
    public class SubmitAnswerDto
    {
        public string StudentId { get; set; }
        public int QuestionId { get; set; }

       
        public List<string> AnswerText { get; set; }
    }
}
