namespace E_Learning_PlatForm.Dto
{
    public class SessionDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<VideoDto> Videos { get; set; }
        public List<ExamDto> Exams { get; set; }
    }
}
