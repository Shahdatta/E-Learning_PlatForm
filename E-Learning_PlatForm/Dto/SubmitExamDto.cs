namespace E_Learning_PlatForm.Dto
{
    public class SubmitExamDto
    {
        public string StudentId { get; set; }
        public int ExamId { get; set; }
        public List<StudentAnswerDto> Answers { get; set; }
    }
}
