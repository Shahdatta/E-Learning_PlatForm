using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class CourseDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }
        public EducationalStage Stage { get; set; }
        public GradeLevel GradeLevel { get; set; }
       public int NumberOfSubscribers { get; set; }
        public int SessionsCount { get; set; }
        public string? Image { get; set; }
        public string TeacherId { get; set; }
    }
}
