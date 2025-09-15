using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class AddCourseDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }
        public EducationalStage Stage { get; set; }
        public GradeLevel GradeLevel { get; set; }
      //  public AcademicStage Stage { get; set; }

        public IFormFile? Image { get; set; }
    }
}
