using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class UpdateStudentDto
    {
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ParentPhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public Gender Gender { get; set; }
        public EducationalStage EducationalStage { get; set; }
        public GradeLevel GradeLevel { get; set; }
        public int Age { get; set; }
        public IFormFile? Image { get; set; }
    }
}
