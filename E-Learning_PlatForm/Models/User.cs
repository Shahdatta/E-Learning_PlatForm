using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace E_Learning_PlatForm.Models
{
    public enum Role {Admin, Teacher , Student}
    public enum GradeLevel
    {
        [Display(Name = "الفرقة الأولى")]
        First = 1,

        [Display(Name = "الفرقة الثانية")]
        Second = 2,

        [Display(Name = "الفرقة الثالثة")]
        Third = 3,

        [Display(Name = "الفرقة الرابعة")]
        Fourth = 4,

        [Display(Name = "الفرقة الخامسة")]
        Fifth = 5,

        [Display(Name = "الفرقة السادسة")]
        Sixth = 6,
       [Display(Name = "أخرى")]
        Other=7
    }

    public enum EducationalStage
    {
        [Display(Name = "المرحلة الابتدائية")]
        PrimaryStage,

        [Display(Name = "المرحلة الإعدادية")]
        PreparatoryStage,

        [Display(Name = "المرحلة الثانوية")]
        SecondaryStage,

        [Display(Name = "المرحلة الجامعية")]
        UndergraduateLevel,

        [Display(Name = "أخرى")]
        Other
    }
    public enum Gender
    {
        [Display(Name = "ذكر")]
        Male,

        [Display(Name = "أنثى")]
        Female
    }
    public class User:IdentityUser
    {
        [Required]
        public string FullName { get; set; }
       public string UserCode { get; set; }
        public  Gender Gender { get; set; }
        public int Age { get; set; }
        public string? ParentPhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? ImagePath { get; set; }
        public string?IdImagePath { get; set; }
       
        public string? Bio {  get; set; }
        public bool? IsActivated { get; set; }
        public GradeLevel? Grade { get; set; }
        public EducationalStage? Stage { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public DateTime RegistirationDate { get; set; } = DateTime.Now;
        public Role Role { get; set; }
        public bool IsDelete { get; set; }=false;
        


        public ICollection<Course>? CreatedCourses { get; set; }

      
        public ICollection<Enrollment>? Enrollments { get; set; }

        public ICollection<EnrollmentRequest>? EnrollmentRequest { get; set; }


        public ICollection<StudentExamResult>? ExamResults { get; set; }

      
        public ICollection<StudentAnswer>? Answers { get; set; }


    }
}
