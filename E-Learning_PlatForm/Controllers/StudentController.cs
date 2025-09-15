using E_Learning_PlatForm.Data;
using E_Learning_PlatForm.Dto;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace E_Learning_PlatForm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize]
    public class StudentController : ControllerBase
    {
        public StudentController(UserManager<User> usermanager, IConfiguration configuration, AppDbContext context, IWebHostEnvironment env)
        {
            _userManager = usermanager;
            this.configuration = configuration;
            _context = context;
            _env = env;
        }

        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration configuration;
        private readonly IWebHostEnvironment _env;
        private bool IsImage(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        private async Task<string> SaveScreenshotAsync(IFormFile file)
        {
            if (!IsImage(file))
                return null;
            var folderPath = Path.Combine(_env.WebRootPath, "ScreenShot");
            Directory.CreateDirectory(folderPath);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var fullPath = Path.Combine(folderPath, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/ScreenShot/" + uniqueFileName;
        }
      


        [HttpGet("StudentProfile/{studentid}")]
        public async Task<IActionResult> GetStudentDetails(string studentid)
        {
            var student = _userManager.Users
    .Where(u => u.Id == studentid)
    .Select(u => new AllStudentDto
    {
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
    }).FirstOrDefault();
            return Ok(student);
        }
        [HttpPut("UpdateStudent/{studentId}")]
        public async Task<IActionResult> UpdateStudent(string studentId, [FromForm] UpdateStudentDto dto)
        {
            var student = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == studentId);
            if (student == null)
                return NotFound("Student not found.");

            // تحديث البيانات الأساسية
            student.FullName = dto.FullName;
            student.PhoneNumber = dto.PhoneNumber;
            student.ParentPhoneNumber = dto.ParentPhoneNumber;
            student.SchoolName = dto.SchoolName;
            student.Gender = dto.Gender;
            student.Stage = dto.EducationalStage;
            student.Grade = dto.GradeLevel;
            student.Age = dto.Age;

            // تحديث الصورة لو فيه صورة
            if (dto.Image != null)
            {
                var folderPath = Path.Combine(_env.WebRootPath, "StudentImages");
                Directory.CreateDirectory(folderPath);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var fullPath = Path.Combine(folderPath, uniqueFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                student.ImagePath = "/StudentImages/" + uniqueFileName;
            }

            var result = await _userManager.UpdateAsync(student);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Student updated successfully." });
        }

        [HttpGet("Teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _userManager.Users
                .Where(u => u.Role == Role.Teacher && u.IsActivated == true && u.IsDelete != true)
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
                })
                .ToListAsync();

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
                    TeacherId= c.TeacherId,
                   
                })
                .ToListAsync();

            if (!courses.Any())
                return NotFound("No courses found.");

            return Ok(courses);
        }
        [HttpGet("CourseDetails/{courseid}")]
        public async Task<IActionResult> GetCourseDetails(int courseid)
        {
            var course = await _context.Courses.FindAsync(courseid);
            if (course == null)
                return NotFound($"Course with ID {courseid} not found.");

            var courseDetails = await _context.Courses
                .Where(c => c.Id == courseid&&c.IsActivated==true)
                .Select(cd => new CourseDetailsDto
                {
                    Id = cd.Id,
                    Title = cd.Title,
                    Description = cd.Description,
                    Price = cd.Price,
                    Stage = cd.Stage,
                    GradeLevel = cd.Grade,
                    Image = cd.ImagePath,
                    TeacherId = cd.TeacherId,
                    NumberOfSubscribers = cd.NumberOfSubscribers,
                    SessionsCount = _context.Sessions.Count(s => s.CourseId == cd.Id)

                })
                .FirstOrDefaultAsync();

            return Ok(courseDetails);
        }


        [HttpPost("EnrollmentRequest/{courseid}")]
        public async Task<IActionResult> MakeEnrollmentRequest(int courseid, [FromForm] StudentRequestDto dto)
        {
            var course = await _context.Courses.FindAsync(courseid);
            if (course == null)
                return NotFound($"Course with ID {courseid} not found.");

            if (string.IsNullOrWhiteSpace(dto.PaymentReference))
                return BadRequest("Payment reference is required.");

            var isPaymentRefUsed = await _context.EnrollmentRequests
                .AnyAsync(r => r.PaymentReference == dto.PaymentReference);

            if (isPaymentRefUsed)
                return BadRequest("This payment reference has already been used.");

            string? imagePath = null;
            if (dto.ScreenShot != null && dto.ScreenShot.Length > 0)
            {
                imagePath = await SaveScreenshotAsync(dto.ScreenShot);
            }

            try
            {
                var request = new EnrollmentRequest
                {
                    CourseId = courseid,
                    StudentId = dto.StudentId,
                    PaymentReference = dto.PaymentReference,
                    PaymentMethod = dto.PaymentMethod,
                    RequestDate = DateTime.UtcNow,
                    Status = Status.Pending,
                    ScreenShotPath = imagePath
                };

                _context.EnrollmentRequests.Add(request);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Enrollment request submitted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet("StudentCourses/{studentid}")]
        public async Task<IActionResult> GetStudentCourses(string studentid)
        {
            var courses = await _context.Enrollments
                .Where(e => e.StudentId == studentid)
                .Include(e => e.Course)
                .Select(e => new StudentCourseDto
                {
                    Id= e.CourseId,
                    Title = e.Course.Title,
                    Description = e.Course.Description,
                    Stage = e.Course.Stage,
                    GradeLevel = e.Course.Grade,
                    Image = e.Course.ImagePath
                       
                })
                .ToListAsync();

            return Ok(courses);
        }
        [HttpGet("StudentCourseContent/{studentId}/{courseId}")]
        public async Task<IActionResult> GetStudentCourseContent(string studentId, int courseId)
        {
            var isEnrolled = await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

            if (!isEnrolled)
                return Unauthorized("You are not enrolled in this course.");

            var course = await _context.Courses
                .Include(c => c.Sessions.Where(s => s.IsPublished)) // 💡 الجلسات المنشورة فقط
                    .ThenInclude(s => s.Videos) // 💡 الفيديوهات المنشورة فقط
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                return NotFound("Course not found");

            var sessions = course.Sessions.Select(s => new SessionDto
            {
                Id = s.Id,
                Title = s.Title,

                Videos = s.Videos
                 
                    .Select(v => new VideoDto
                    {
                        Id = v.Id,
                        Title = v.Title,
                        VideoUrl = v.FileName
                    }).ToList(),

                Exams = _context.Exams
                    .Where(e => e.SessionId == s.Id) // 💡 الامتحانات المنشورة فقط
                    .Select(e => new ExamDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        StartDate = e.StartTime
                    }).ToList()
            }).ToList();

            var result = new StudentCourseContentDto
            {
                CourseTitle = course.Title,
                Sessions = sessions
            };

            return Ok(result);
        }
        [HttpPost("TrackView")]
        public async Task<IActionResult> TrackView([FromBody] TrackViewDto dto)
        {
            var videoView = await _context.VideoViews
                .FirstOrDefaultAsync(v => v.StudentId == dto.StudentId && v.VideoId == dto.VideoId);

            if (videoView == null)
                return NotFound("View record not found for this student and video.");

            if (videoView.ViewsCount >= videoView.AllowedViews)
                return BadRequest("View limit reached for this video.");

            videoView.ViewsCount += 1;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "View counted.",
                currentCount = videoView.ViewsCount,
                remaining = videoView.AllowedViews - videoView.ViewsCount
            });
        }
        [HttpGet("AllowedViews/{studentId}/{videoId}")]
        public async Task<IActionResult> GetAllowedViewForVideo(string studentId, int videoId)
        {
            var view = await _context.VideoViews
                .Include(v => v.Video)
                .FirstOrDefaultAsync(v => v.StudentId == studentId && v.VideoId == videoId);

            if (view == null)
            {
                return NotFound("No view record found for this student and video.");
            }

            return Ok(new
            {
                VideoId = view.VideoId,
                VideoTitle = view.Video.Title,
                AllowedCount = view.AllowedViews,
                ViewedCount = view.ViewsCount,
                RemainingViews = view.AllowedViews - view.ViewsCount
            });
        }



        [HttpPost("RequestForExtensionViews")]
        public async Task<IActionResult> MakeRequestForExtensionViews([FromBody] ExtensionViewsDto dto)
        {
            // التحقق من وجود فيديو المشاهدة
            var videoView = await _context.VideoViews
                .FirstOrDefaultAsync(v => v.StudentId == dto.StudentId && v.VideoId == dto.VideoId);

            if (videoView == null)
                return NotFound("Video view record not found for this student and video.");

            // التحقق من وجود طلب سابق
            var existingRequest = await _context.ViewExtensionRequests
                .FirstOrDefaultAsync(r => r.VideoViewId == videoView.Id && r.Status == Status.Pending);

            if (existingRequest != null)
                return BadRequest("There is already a pending request for this video view.");

            // إنشاء الطلب
            var request = new ViewExtensionRequest
            {
                VideoViewId = videoView.Id,
                Reason = dto.Reason,
                Status = Status.Pending
            };

            _context.ViewExtensionRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Request submitted successfully." });
        }

        [HttpGet("StreamVideo/{fileName}")]
        public IActionResult StreamVideo(string fileName)
        {
            var path = Path.Combine(_env.WebRootPath, "ProtectedVideos", fileName);

            if (!System.IO.File.Exists(path))
                return NotFound();

            // تحديد نوع الملف تلقائيًا من الامتداد
            var mimeType = GetMimeType(path);

            var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            return File(stream, mimeType);
        }

        // ميثود مساعدة لتحديد نوع الملف حسب الامتداد
        private string GetMimeType(string filePath)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(filePath, out var contentType))
            {
                contentType = "application/octet-stream"; // default
            }

            return contentType;
        }

        [HttpGet("StudentAllRequests/{studentId}")]
        public async Task<IActionResult> GetStudentAllRequests(string studentId)
        {
            // Enrollment Requests
            var enrollments = await _context.EnrollmentRequests
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                .Select(e => new
                {
                    Type = "EnrollmentRequest",
                    CourseTitle = e.Course.Title,
                    Status = e.Status.ToString(),
                    Date = e.RequestDate
                }).ToListAsync();

            // View Extension Requests
            var extensions = await (
         from request in _context.ViewExtensionRequests
         join video in _context.Videos on request.VideoView.VideoId equals video.Id
         join session in _context.Sessions on video.SessionId equals session.Id
         join course in _context.Courses on session.CourseId equals course.Id
         where request.VideoView.StudentId == studentId
         select new
         {
             Type = "ViewExtensionRequest",
             CourseTitle = course.Title,
             VideoTitle = video.Title,
             Reason = request.Reason,
             Status = request.Status.ToString(),
             // لو عندك تاريخ، لو مش موجود شيل السطر ده
         }).ToListAsync();
            return Ok(new
            {
                EnrollmentRequests = enrollments,
                ViewExtensionRequests = extensions
            });
        }
        [HttpGet("AvailableExamsInSessions/{studentId}")]
        public async Task<IActionResult> GetAvailableExamsInSessions(string studentId)
        {
            var now = DateTime.UtcNow;

            // الخطوة 1: نجيب الكورسات اللي الطالب مشترك فيها
            var enrolledCourseIds = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => e.CourseId)
                .ToListAsync();

            // الخطوة 2: نجيب السيشنز اللي تبع الكورسات دي
            var sessionIds = await _context.Sessions
                .Where(s => enrolledCourseIds.Contains(s.CourseId))
                .Select(s => s.Id)
                .ToListAsync();

            // الخطوة 3: نعرض الامتحانات اللي داخل السيشنز دي، ووقتها بدأ
            var exams = await _context.Exams
                .Where(ex => sessionIds.Contains((int)ex.SessionId)
                         )
                .Select(ex => new
                {
                    ex.Id,
                    ex.Title,
                    ex.StartTime,
                    ex.EndTime,
                    ex.DurationMinutes,
                    SessionTitle = ex.Session.Title,
                    CourseTitle = ex.Session.Course.Title,
                    SessionId = ex.Session.Id,
                    CourseId = ex.Session.Course.Id,
                })
                .ToListAsync();

            return Ok(exams);
        }
        [HttpPost("StartExam")]
        public async Task<IActionResult> StartExam([FromBody] StartExamDto dto)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Answers) // لو عندك اختيارات
                .FirstOrDefaultAsync(e => e.Id == dto.ExamId);

            if (exam == null)
                return NotFound("الامتحان غير موجود");

            var now = DateTime.UtcNow;

            //if (now < exam.StartTime || now > exam.EndTime)
            //    return BadRequest("الامتحان غير متاح حاليًا");

            // هل الطالب بدأ أو سلّم قبل كده؟
            //var existingResult = await _context.StudentExamResults
            //    .FirstOrDefaultAsync(r => r.StudentId == dto.StudentId && r.ExamId == dto.ExamId);

            //if (existingResult != null)
            //    return BadRequest("لقد بدأت هذا الامتحان بالفعل");

            // نسجل بداية الامتحان
            var newResult = new StudentExamResult
            {
                StudentId = dto.StudentId,
                ExamId = dto.ExamId,
                TotalScore = 0,
               
                SubmittedAt = DateTime.MinValue // لسه ما سلّمش
            };

            _context.StudentExamResults.Add(newResult);
            await _context.SaveChangesAsync();

            var questions = exam.Questions.Select(q => new
            {
                QuestionId = q.Id,
                q.Text,
                q.Type,
                Choices = q.Answers.Select(c => new { c.Id, c.Text })
            });

            return Ok(new
            {
                ExamTitle = exam.Title,
                DurationMinutes = exam.DurationMinutes,
                Questions = questions
            });
        }
        [HttpGet("GetExamQuestions/{examId}")]
        public async Task<IActionResult> GetExamQuestions(int examId)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(e => e.Id == examId);

            if (exam == null)
                return NotFound("الامتحان غير موجود");

            var questions = exam.Questions.Select(q => new
            {
                q.Id,
                q.Text,
                q.Type,
                Answers = q.Answers.Select(a => new
                {
                    a.Id,
                    a.Text
                })
            });

            return Ok(questions);
        }

        [HttpPost("SubmitExam")]
        public async Task<IActionResult> SubmitExam([FromBody] SubmitExamDto dto)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(e => e.Id == dto.ExamId);

            if (exam == null)
                return NotFound("الامتحان غير موجود");

            double totalScore = 0;

            foreach (var answerDto in dto.Answers)
            {
                var question = exam.Questions.FirstOrDefault(q => q.Id == answerDto.QuestionId);
                if (question == null) continue;

                var studentAnswer = new StudentAnswer
                {
                    StudentId = dto.StudentId,
                    QuestionId = question.Id,
                    AnswerText = string.Join(";", answerDto.AnswerText),
                    SubmittedAt = DateTime.UtcNow
                };

                if (question.Type == QuestionType.MCQ || question.Type == QuestionType.TrueFalse)
                {
                    var correctAnswer = question.Answers.FirstOrDefault(a => a.IsCorrect);
                    studentAnswer.IsCorrect = correctAnswer != null &&
                        answerDto.AnswerText.FirstOrDefault()?.Trim().ToLower() == correctAnswer.Text.Trim().ToLower();
                    studentAnswer.Score = studentAnswer.IsCorrect == true ? question.Score : 0;
                }
                else if (question.Type == QuestionType.MultipleChoice)
                {
                    var correctAnswers = question.Answers.Where(a => a.IsCorrect).Select(a => a.Text.Trim().ToLower()).ToList();
                    var studentAnswers = answerDto.AnswerText.Select(a => a.Trim().ToLower()).ToList();

                    bool isExactlyCorrect = !correctAnswers.Except(studentAnswers).Any() &&
                                            !studentAnswers.Except(correctAnswers).Any();

                    studentAnswer.IsCorrect = isExactlyCorrect;
                    studentAnswer.Score = isExactlyCorrect ? question.Score : 0;
                }
                else
                {
                    studentAnswer.IsCorrect = null;
                    studentAnswer.Score = null;
                }

                if (studentAnswer.Score.HasValue)
                    totalScore += studentAnswer.Score.Value;

                _context.StudentAnswers.Add(studentAnswer);
            }

            await _context.SaveChangesAsync();

            // احسب الدرجة الكاملة للامتحان
            double maxScore = exam.Questions.Sum(q => q.Score);

            // خزّن النتيجة
            var examResult = await _context.StudentExamResults
      .FirstOrDefaultAsync(r => r.StudentId == dto.StudentId && r.ExamId == dto.ExamId);

            if (examResult == null)
                return BadRequest("لم يتم بدء هذا الامتحان بعد");

            examResult.TotalScore = totalScore;
            examResult.MaxScore = maxScore;
            examResult.SubmittedAt = DateTime.UtcNow;


           
            await _context.SaveChangesAsync();

            return Ok("تم تسليم الامتحان وتسجيل الدرجات بنجاح");
        }


        [HttpGet("StudentExamGrade")]
        public async Task<IActionResult> GetStudentExamGrade([FromQuery] string studentId, [FromQuery] int examId)
        {
            try
            {
                var result = await _context.StudentExamResults
                    .Include(r => r.Exam)
                        .ThenInclude(e => e.Questions)
                    .Include(r => r.Exam)
                        .ThenInclude(e => e.Session)
                            .ThenInclude(s => s.Course)
                    .FirstOrDefaultAsync(r => r.StudentId == studentId && r.ExamId == examId);

                if (result == null)
                    return NotFound("Exam result not found for this student.");

                var maxScore = result.Exam.Questions.Sum(q => q.Score);
                var percentage = maxScore == 0 ? 0 : Math.Round((result.TotalScore / maxScore) * 100, 2);

                var response = new
                { CourseId = result.Exam.Session?.Course?.Id,
                    CourseTitle = result.Exam.Session?.Course?.Title,
                    SessionTille = result.Exam.Session?.Title,
                    SessionId = result.Exam.Session?.Id,
                    ExamTitle = result.Exam.Title,
                    TotalScore = result.TotalScore,
                    MaxScore = maxScore,
                    Percentage = percentage,
                    SubmittedAt = result.SubmittedAt
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }



        [HttpGet("StudentExamGrades/{studentId}")]
        public async Task<IActionResult> GetStudentExamGrades(string studentId)
        {
            var results = await _context.StudentExamResults
                .Where(r => r.StudentId == studentId)
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Questions)
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Session)
                        .ThenInclude(s => s.Course)
                .ToListAsync();

            if (results == null || results.Count == 0)
                return NotFound("No exam results found for this student.");

            var response = results.Select(r =>
            {
                var maxScore = r.Exam.Questions.Sum(q => q.Score);
                var percentage = maxScore == 0 ? 0 : Math.Round((r.TotalScore / maxScore) * 100, 2);

                return new
                {
                    CourseId = r.Exam.Session?.Course?.Id,
                    CourseTitle = r.Exam.Session?.Course?.Title,
                    SessionTille = r.Exam.Session?.Title,
                    SessionId = r.Exam.Session?.Id,
                    ExamTitle = r.Exam.Title,
                    TotalScore = r.TotalScore,
                    MaxScore = maxScore,
                    Percentage = percentage
                };
            }).ToList();

            return Ok(response);
        }


        [HttpPost("exam-retake-request")]
        public async Task<IActionResult> CreateRetakeRequest([FromBody] CreateExamRetakeRequestDto dto)
        {
          
             var studentExists = await _context.Users.AnyAsync(u => u.Id == dto.StudentId);
            if (!studentExists)
                return NotFound(new { message = "Student not found." });

            var existingExam = await _context.Exams.FindAsync(dto.ExamId);
            if (existingExam == null)
                return NotFound(new { message = "Exam not found." });
            var lastAttempt = await _context.ExamAttempts
    .Where(a => a.StudentId == dto.StudentId && a.ExamId == dto.ExamId)
    .OrderByDescending(a => a.AttemptNumber)
    .FirstOrDefaultAsync();

            if (lastAttempt == null || lastAttempt.IsPassed)
                return BadRequest(new { message = "You cannot request a retake unless you have failed the exam." });


            var alreadyRequested = await _context.ExamRetakeRequests
                .AnyAsync(r => r.ExamId == dto.ExamId && r.StudentId == dto.StudentId && r.Status == Status.Pending);

            if (alreadyRequested)
                return BadRequest(new { message = "You already submitted a request for this exam." });

            var request = new ExamRetakeRequest
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                Reason = dto.Reason,
                Status = Status.Pending,
                RequestDate = DateTime.UtcNow
            };

            _context.ExamRetakeRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Retake request submitted successfully." });
        }







    }
}
