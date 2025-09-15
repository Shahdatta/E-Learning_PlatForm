namespace E_Learning_PlatForm.Dto
{
    public class StudentCourseContentDto
    {
        public string CourseTitle { get; set; }
        public List<SessionDto> Sessions { get; set; }
        public List<ExamDto> Exams { get; set; }
    }
}
