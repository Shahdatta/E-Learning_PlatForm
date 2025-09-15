namespace E_Learning_PlatForm.Dto
{
    public class UpdateTeacherDto
    {
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? Bio { get; set; }
        public int DepartmentId { get; set; }
        public IFormFile? Image { get; set; }

    }
}
