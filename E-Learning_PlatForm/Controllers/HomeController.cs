using E_Learning_PlatForm.Data;
using E_Learning_PlatForm.Dto;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_PlatForm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        public HomeController(UserManager<User> usermanager, IConfiguration configuration, AppDbContext context)
        {
            _userManager = usermanager;
            this.configuration = configuration;
            _context = context;
        }

        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration configuration;
     
        [HttpGet("Teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = _userManager.Users
                .Where(u => u.Role == Role.Teacher&&u.IsDelete!=true&&u.IsActivated==true)
                .Select(u => new AllTeacherDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    SchoolName = u.SchoolName,
                    Bio = u.Bio,
                    DepartmentId = (int)u.DepartmentId,
                    IsAcivated = u.IsActivated ?? false,
                    Image = u.ImagePath,
                    RegistirationDate = u.RegistirationDate
                }).ToList();

            return Ok(teachers);
        }
        [HttpGet("AllCourses")]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses.Where(c=>c.IsActivated==true)
                .Select(c => new AllCoursesDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    Stage = c.Stage,
                    GradeLevel = c.Grade,
                    IsActivated = c.IsActivated,
                    Image = c.ImagePath,
                    TeacherId = c.TeacherId,
                })
                .ToListAsync();

            if (!courses.Any())
                return NotFound("No courses found.");

            return Ok(courses);
        }
    }
}
