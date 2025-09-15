using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_PlatForm.Dto
{
    public class AllTeacherDto
    {

        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string SchoolName { get; set; }
        public string? Bio { get; set; }
        public int DepartmentId { get; set; }
        public bool IsAcivated { get; set; }

        public string? Image { get; set; }
        public DateTime RegistirationDate { get; set; }
    }
}
