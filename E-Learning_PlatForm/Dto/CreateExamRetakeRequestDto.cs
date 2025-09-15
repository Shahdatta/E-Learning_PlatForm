namespace E_Learning_PlatForm.Dto
{
    public class CreateExamRetakeRequestDto
    {
        public string StudentId { get; set; }
        public int ExamId { get; set; }
        public string Reason { get; set; }
    }
}
