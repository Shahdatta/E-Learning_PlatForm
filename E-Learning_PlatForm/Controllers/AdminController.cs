using E_Learning_PlatForm.Data;
using E_Learning_PlatForm.Dto;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Net;
using System.Web;

namespace E_Learning_PlatForm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        public AdminController(UserManager<User> usermanager, IConfiguration configuration, AppDbContext context)
        {
            _userManager = usermanager;
            this.configuration = configuration;
            _context = context;
        }

        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration configuration;
        private async Task SendEmailAsync(string email, string subject, string message)
        {
            using var client = new SmtpClient(configuration["EmailSettings:SmtpServer"], int.Parse(configuration["EmailSettings:SmtpPort"]))
            {
                Credentials = new NetworkCredential(configuration["EmailSettings:SmtpUser"], configuration["EmailSettings:SmtpPass"]),
                EnableSsl = true
            };


            var mailMessage = new MailMessage
            {
                From = new MailAddress(configuration["EmailSettings:SmtpUser"]),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
        }
        [HttpGet("Teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = _userManager.Users
                .Where(u => u.Role == Role.Teacher)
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
        [HttpPatch("Activate_Account")]
        public async Task<IActionResult> ActivateAccount([FromBody] ActivateAccountDto dto)
        {
            var teacher = await _userManager.Users
                .Where(u => u.Role == Role.Teacher && u.Id == dto.TeacherId)
                .FirstOrDefaultAsync();

            if (teacher == null)
            {
                return NotFound("Teacher not found.");
            }

            teacher.IsActivated = true;
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(teacher);
            var confirmationLink = Url.Action("ConfirmEmail", "Account",
                new { memberkey = teacher.Id, tokenresult = HttpUtility.UrlEncode(token) },
                Request.Scheme);

            await SendEmailAsync(teacher.Email, "Confirm your email",
                $"You are Accepted by the Admin Please confirm your email by clicking this link: {confirmationLink}");


            await _userManager.UpdateAsync(teacher);

            return Ok(new { message = "Teacher account activated successfully." });
        }

        [HttpGet("AllCourses")]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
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
        [HttpPatch("ActivateCourse")]
        public async Task<IActionResult> ActivateCourse([FromBody] ActivateCourseDto dto)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId);

            if (course == null)
            {
                return NotFound("Course not found.");
            }

            course.IsActivated = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Course activated successfully." });
        }
        [HttpGet("Students")]
        public async Task<IActionResult> GetAllStudent()
        {
            var students = _userManager.Users
                .Where(u => u.Role == Role.Student)
                .Select(u => new AllStudentDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    SchoolName = u.SchoolName,
                    Gender = u.Gender,
                    ParentPhoneNumber = u.ParentPhoneNumber,
                    EducationalStage = u.Stage,
                    GradeLevel = u.Grade,
                    Image = u.ImagePath,
                    Age = u.Age,
                    RegistirationDate = u.RegistirationDate
                })
                .ToList();

            return Ok(students);
        }
        [HttpGet("StudentRequests")]
        public async Task<IActionResult> StudentRequestsDetails()
        {
            var requests = await _context.EnrollmentRequests
                .Include(sr => sr.Student)
                .Include(sr => sr.Course)
                .Select(sr => new StudentRequestsDto
                {
                    RequestId = sr.Id,
                    FullName = sr.Student.FullName,
                    Email = sr.Student.Email,
                    PaymentReference = sr.PaymentReference,
                    PaymentMethod = sr.PaymentMethod.ToString(),
                    CoursePrice = sr.Course.Price,
                    status = sr.Status,
                    ScreenShotUrl = sr.ScreenShotPath

                })
                .ToListAsync();

            return Ok(requests);
        }
        [HttpPatch("RequestStatus/{requestid}")]
        public async Task<IActionResult> UpdateRequestStatus(int requestid, [FromBody] RequestStatusDto dto)
        {
            var request = await _context.EnrollmentRequests
                .Include(r => r.Course)
                .FirstOrDefaultAsync(r => r.Id == requestid);

            if (request == null)
                return NotFound("Request not found");

            var student = await _userManager.FindByIdAsync(request.StudentId);
            if (student == null)
                return NotFound("Student not found");

            request.Status = dto.Status;

            if (dto.Status == Status.Approved)
            {
                // تأكيد إن الطالب مش متسجل بالفعل في نفس الكورس
                bool alreadyEnrolled = await _context.Enrollments
                    .AnyAsync(e => e.StudentId == request.StudentId && e.CourseId == request.CourseId);

                if (!alreadyEnrolled)
                {
                    var enrollment = new Enrollment
                    {
                        StudentId = request.StudentId,
                        CourseId = request.CourseId,
                        EnrolledAt = DateTime.UtcNow
                    };
                    _context.Enrollments.Add(enrollment);
                    request.Course.NumberOfSubscribers += 1;
                }
            }

            await _context.SaveChangesAsync();

            if (request.Status == Status.Approved)
            {
                await SendEmailAsync(student.Email, "تم قبول طلب التسجيل",
   $"عزيزي/عزيزتي {student.FullName}،\n\n" +
   $"نهنئك! تم قبول طلبك للتسجيل في الكورس \"{request.Course.Title}\".\n\n" +
   $"كود المادة: {request.Course.CourseCode}\n" +
   $"يمكنك الآن البدء في التعلم والوصول إلى محتوى الكورس.\n\n" +
   $"مع تحيات فريق E-Learning");



                return Ok(new { Message = "Account approved. Confirmation email sent." });
            }
            else if (request.Status == Status.Rejected)
            {
                await SendEmailAsync(student.Email, "تم رفض طلب التسجيل",
             $"عزيزي/عزيزتي {student.FullName}،\n\n" +
            $"نأسف لإبلاغك بأنه قد تم رفض طلبك للتسجيل في الكورس \"{request.Course.Title}\".\n" +
            $"يرجى التأكد من رقم عملية الدفع والمحاولة مرة أخرى لاحقًا.\n\n" +
               $"مع تحيات فريق E-Learning.");

            }

            return Ok("Request status updated successfully.");
        }
        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteStudent(string id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDelete == false);

            if (user == null)
                return NotFound($"Student with ID {id} not found or already deleted.");

            user.IsDelete = true;
            await _userManager.UpdateAsync(user);

            return Ok($"User with ID {id} has been soft-deleted.");
        }

        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment([FromBody] CreateDepartmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "Department name is required." });

            var department = new Department
            {
                Name = dto.Name
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Department added successfully", department.Id });
        }
    }








    
}

