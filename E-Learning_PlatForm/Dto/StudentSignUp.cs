using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_PlatForm.Dto
{
    public class StudentSignUp
    {
        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(30, ErrorMessage = "First Name cannot exceed 30 characters.")]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z ]+$", ErrorMessage = "First Name can only contain Arabic and English letters with spaces.")]

        public string FullName { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")] // Use your custom attribute here
        public string ConfirmPassword { get; set; }
        [Required]
        [RegularExpression(@"^\d{1,11}$", ErrorMessage = "Phone number must be numeric and cannot exceed 11 digits.")]
        public string PhoneNumber { get; set; }
        [Required]
        public Gender Gender { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [RegularExpression(@"^\d{1,11}$", ErrorMessage = "Phone number must be numeric and cannot exceed 11 digits.")]
        public string ParentPhoneNumber { get; set; }
        [Required]
        public string SchoolName { get; set; }
        [Required]
        public EducationalStage EducationalStage { get; set; }
        [Required]
        public GradeLevel GradeLevel { get; set; }
      

       // [Required]
       // public AcademicStage AcademicStage { get; set; }


    }
}
