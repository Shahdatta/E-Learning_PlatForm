using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_PlatForm.Dto
{
    public class AllStudentDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string SchoolName { get; set; }

        [Required]
        public Gender Gender { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [RegularExpression(@"^\d{1,11}$", ErrorMessage = "Phone number must be numeric and cannot exceed 11 digits.")]
        public string ParentPhoneNumber { get; set; }

        [Required]
        public EducationalStage? EducationalStage { get; set; }
        [Required]
        public GradeLevel? GradeLevel { get; set; }
        public string? Image { get; set; }
        public DateTime RegistirationDate { get; set; }
    }
}
