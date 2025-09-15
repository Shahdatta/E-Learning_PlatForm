using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class StudentCourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public EducationalStage Stage { get; set; }
        public GradeLevel GradeLevel { get; set; }
        //  public AcademicStage Stage { get; set; }

        public string? Image { get; set; }
    }
}
