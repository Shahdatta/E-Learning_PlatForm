using Azure.Core;
using E_Learning_PlatForm.Dto;
using E_Learning_PlatForm.Helper;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;

using System.Text;

using System.Web;
using System.Security.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using E_Learning_PlatForm.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.StaticFiles;


namespace E_Learning_PlatForm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles = "Teacher")]
    public class TeacherController : ControllerBase
    {

        public TeacherController(UserManager<User> usermanager, IConfiguration configuration, AppDbContext context, IUrlHelperFactory urlHelperFactory, IWebHostEnvironment env
)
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
        private bool IsVideo(IFormFile file)
        {
            var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".mkv", ".flv", ".webm" };
            var allowedMimeTypes = new[] {
        "video/mp4", "video/x-msvideo", "video/quicktime",
        "video/x-ms-wmv", "video/x-matroska", "video/x-flv", "video/webm"
    };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension) && allowedMimeTypes.Contains(file.ContentType);
        }
        public static string GenerateRandomCourseCode(int length = 6)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }


        [HttpPost("AddCourse/{teacherid}")]
        public async Task<IActionResult> AddCourse([FromForm] AddCourseDto dto, string teacherid)
        {
            var teacher = await _context.Users.FirstOrDefaultAsync(u => u.Id == teacherid);

            if (teacher == null)
                return NotFound("Teacher not found.");

            if (teacher.IsActivated==null)
                return Unauthorized("Your account is not active. Please contact admin.");
            string? imagePath = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                if (!IsImage(dto.Image))
                    return BadRequest(new{ Message = "Only image files are allowed for Course photo." });
                var folderPath = Path.Combine(_env.WebRootPath, "CourseImages");

                Directory.CreateDirectory(folderPath); // يتأكد إنه موجود

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var fullPath = Path.Combine(folderPath, uniqueFileName);
                Console.WriteLine(fullPath);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                imagePath = "/CourseImages/" + uniqueFileName;
            }

            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                TeacherId = teacherid,
                IsDeleted=false,
                Stage = dto.Stage,
                Grade = dto.GradeLevel,
                CourseCode = GenerateRandomCourseCode(),
                NumberOfSubscribers = 0,
                ImagePath = imagePath, 


                CreatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Course added successfully", courseId = course.Id });
        }

        [HttpGet("AllCourses/{teacherId}")]
        public async Task<IActionResult> GetCourses(string teacherId)
        {
            var courses = await _context.Courses
                .Where(c => c.TeacherId == teacherId&&c.IsActivated==true)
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
                    TeacherId= c.TeacherId
                    
                })
                .ToListAsync();

            return Ok(courses); // بترجع حتى لو فاضية []
        }
        [HttpPost("AddSession/{courseid}")]
        public async Task<IActionResult> AddSession([FromBody] AddSessionDto dto, int courseid)
        {
            var course = await _context.Courses
     .FirstOrDefaultAsync(c => c.Id == courseid && c.IsActivated == true);

            if (course == null)
                return NotFound($"Course with ID {courseid} not found or not activated.");
            var isOrderExists = await _context.Sessions
        .AnyAsync(s => s.CourseId == courseid && s.Order == dto.Order);

            if (isOrderExists)
                return BadRequest($"A session with order {dto.Order} already exists for this course.");

            var session = new Session
            {
                Title = dto.Title,
                Content = dto.Content,
                Order = dto.Order,
                CourseId = courseid,
                PublishDate = dto.PublishDate,
                IsPublished = dto.PublishDate.HasValue && dto.PublishDate.Value <= DateTime.UtcNow,
                EndPublish= DateTime.UtcNow,

            };
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Session added successfully", sessionid = session.Id });
        }
        [HttpPut("UpdateSession/{sessionid}")]
        public async Task<IActionResult> UpdateSession(int sessionid, [FromBody] AddSessionDto dto)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(s => s.Id == sessionid);

            if (session == null)
                return NotFound("Session not found.");

            // التأكد من أن الـ order الجديد لا يتكرر داخل نفس الكورس
            var isOrderExists = await _context.Sessions
                .AnyAsync(s => s.CourseId == session.CourseId && s.Order == dto.Order && s.Id != sessionid);

            if (isOrderExists)
                return BadRequest($"A session with order {dto.Order} already exists for this course.");

            session.Title = dto.Title;
            session.Content = dto.Content;
            session.Order = dto.Order;
            session.PublishDate = dto.PublishDate;
            session.IsPublished = dto.PublishDate.HasValue && dto.PublishDate.Value <= DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Session updated successfully.");
        }

        [HttpGet("AllSessions/{courseid}")]
        public async Task<IActionResult>GetAllSessions(int courseid)
        {
            var course = await _context.Courses.FindAsync(courseid);
            if (course == null)
                return NotFound($"Course with ID {courseid} not found.");

            var sessions = await _context.Sessions
               .Where(s => s.CourseId == courseid)
               .Select(s => new AllSessionsDto
               {
                   Id= s.Id,
                  Title=s.Title,
                  Content=s.Content,
                  Order = s.Order,
                  PublishDate=s.PublishDate,
               })
               .ToListAsync();

            return Ok(sessions);

        }
        [HttpPost("AddVideoToSession/{sessionid}")]
        public async Task<IActionResult> AddVideoToSession([FromForm] AddVideoDto dto, int sessionid)
        {
            var session = await _context.Sessions.FindAsync(sessionid);
            if (session == null)
                return NotFound($"Session with ID {sessionid} not found.");

            string? fileName = null;

            if (dto.Video != null && dto.Video.Length > 0)
            {
                if (!IsVideo(dto.Video))
                    return BadRequest(new { Message = "Only video files are allowed." });

                var folderPath = Path.Combine(_env.WebRootPath, "ProtectedVideos");
                Directory.CreateDirectory(folderPath);

                fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Video.FileName);
                var fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await dto.Video.CopyToAsync(stream);
                }
            }

            var video = new Video
            {
                Title = dto.Title,
                FileName = fileName, // مهم: نحتفظ بالاسم فقط
                Type = dto.Type,
                Duration = dto.Duration,
                SessionId = sessionid
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Video added successfully", videoId = video.Id });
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



        [HttpPut("UpdateVideo/{videoId}")]
        public async Task<IActionResult> UpdateVideo(int videoId, [FromForm] AddVideoDto dto)
        {
            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
                return NotFound($"Video with ID {videoId} not found.");

            // تحديث الفيديو نفسه لو تم رفع فيديو جديد
            if (dto.Video != null && dto.Video.Length > 0)
            {
                if (!IsVideo(dto.Video))
                    return BadRequest(new { Message = "Only video files are allowed." });

                var folderPath = Path.Combine(_env.WebRootPath, "ProtectedVideos");
                Directory.CreateDirectory(folderPath);

                var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Video.FileName);
                var newFilePath = Path.Combine(folderPath, newFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await dto.Video.CopyToAsync(stream);
                }

                // حذف الملف القديم
                if (!string.IsNullOrEmpty(video.FileName))
                {
                    var oldFilePath = Path.Combine(folderPath, video.FileName);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                video.FileName = newFileName;
            }

            // تحديث البيانات النصية
            video.Title = dto.Title;
            video.Type = dto.Type;
            video.Duration = dto.Duration;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Video updated successfully", videoId = video.Id });
        }

        //[HttpPost("AddVideoToCourse/{courseid}")]
        //public async Task<IActionResult> AddVideoToCourse([FromBody] AddVideoDto dto, int courseid)
        //{
        //    var course = await _context.Courses.FindAsync(courseid);
        //    if (course == null)
        //        return NotFound($"Session with ID {courseid} not found.");
        //    string? videoPath = null;
        //    if (dto.Video != null && dto.Video.Length > 0)
        //    {
        //        var folderPath = Path.Combine(_env.WebRootPath, "CourseVideos");
        //        Directory.CreateDirectory(folderPath);

        //        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Video.FileName);
        //        var fullPath = Path.Combine(folderPath, uniqueFileName);
        //        Console.WriteLine(fullPath);

        //        using (var stream = new FileStream(fullPath, FileMode.Create))
        //        {
        //            await dto.Video.CopyToAsync(stream);
        //        }

        //        videoPath = "/CourseVideos/" + uniqueFileName;
        //    }
        //        var video = new Video
        //    {
        //        Title = dto.Title,
        //        Url = videoPath,
        //        Type = dto.Type,
        //        Duration = dto.Duration,

        //        CourseId = courseid

        //    };
        //    _context.Videos.Add(video);
        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Video added successfully", videoId = video.Id });
        //}
        [HttpGet("AllVideoForSession/{sessionid}")]
        public async Task<IActionResult> GetAllVideoForSession(int sessionid)
        {
            var session = await _context.Sessions.FindAsync(sessionid);
            if (session == null)
                return NotFound($"Session with ID {sessionid} not found.");

            var vidoes = await _context.Videos
    .Where(v => v.SessionId == sessionid)
    .Select(v => new AllVideosDto
    {
        Id= v.Id,
      Title= v.Title,
      FileName= v.FileName,
      Type= v.Type,
      Duration = v.Duration,
    })
    .ToListAsync();

            return Ok(vidoes);

        }
        //[HttpGet("AllVideoForCourse/{courseid}")]
        //public async Task<IActionResult> AllVideoForCourse(int courseid)
        //{
        //    var course = await _context.Courses.FindAsync(courseid);
        //    if (course == null)
        //        return NotFound($"Course with ID {courseid} not found.");

        //    var videos = await _context.Videos
        //        .Include(v => v.Session)
        //        .Where(v => v.Session.CourseId == courseid)
        //        .Select(v => new AllVideosDto
        //        {
        //            Title = v.Title,
        //            Url = v.Url,
        //            Type = v.Type,
        //            Duration = v.Duration
        //        })
        //        .ToListAsync();

        //    return Ok(videos);
        //}

        [HttpPost("AddExamToSession/{sessionid}")]
public async Task<IActionResult> AddExamToSession(int sessionid, [FromBody]AddExamDto dto)
        {
            var session = await _context.Sessions.FindAsync(sessionid);
            if (session == null)
                return NotFound($"Session with ID {sessionid} not found.");

            var exam = new Exam
            {
                Title = dto.Title,
                Type = dto.Type,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DurationMinutes = dto.DurationMinutes,
                IsPublished = true,

                SessionId = sessionid

            };
            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exam added successfully", examid = exam.Id });
        }
        [HttpPut("UpdateExam/{examId}")]
        public async Task<IActionResult> UpdateExam(int examId, [FromBody] AddExamDto dto)
        {
            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null)
                return NotFound($"Exam with ID {examId} not found.");

            // تحديث البيانات
            exam.Title = dto.Title;
            exam.Type = dto.Type;
            exam.StartTime = dto.StartTime;
            exam.EndTime = dto.EndTime;
            exam.DurationMinutes = dto.DurationMinutes;
            exam.IsPublished = dto.StartTime <= DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Exam updated successfully", examId = exam.Id });
        }


        //[HttpPost("AddExamToCourse/{courseid}")]
        //public async Task<IActionResult> AddExamToCourse(int courseid, [FromBody] AddExamDto dto)
        //{
        //    var course = await _context.Courses.FindAsync(courseid);
        //    if (course == null)
        //        return NotFound($"Session with ID {courseid} not found.");

        //    var exam = new Exam
        //    {
        //        Title = dto.Title,
        //        Type = dto.Type,
        //        StartTime = dto.StartTime,
        //        EndTime = dto.EndTime,
        //        DurationMinutes = dto.DurationMinutes,
        //        IsPublished = dto.PublishDate.HasValue && dto.PublishDate.Value <= DateTime.UtcNow,
              
        //        CourseId = courseid

        //    };
        //    _context.Exams.Add(exam);
        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Exam added successfully", examid = exam.Id });
        //}
        [HttpGet("AllExams/{sessionid}")]
        public async Task<IActionResult> GetAllExams(int sessionid)
        {
            var session = await _context.Sessions.FindAsync(sessionid);
            if (session == null)
                return NotFound($"Session with ID {sessionid} not found.");

            var exams = await _context.Exams
                .Where(e => e.SessionId == sessionid)
                .Select(e => new AllExamDto
                {
                    Id= e.Id,
                    Title = e.Title,
                    Type = e.Type,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    DurationMinutes = e.DurationMinutes,
                   
                   IsPublished = e.StartTime <= DateTime.UtcNow,
                    NumberOfQuestion = _context.Questions.Count(q => q.ExamId == e.Id),
                    ExamScore = _context.Questions
                                    .Where(q => q.ExamId == e.Id)
                                    .Sum(q => (int?)q.Score) ?? 0
                })
                .ToListAsync();

            return Ok(exams);
        }
        //[HttpGet("AllExamsForCourse/{courseid}")]
        //public async Task<IActionResult> GetAllExamsForCourse(int courseid)
        //{
        //    var course = await _context.Courses.FindAsync(courseid);
        //    if (course == null)
        //        return NotFound($"Course with ID {courseid} not found.");

        //    var exams = await _context.Exams
        //        .Where(e =>
        //            (e.CourseId == courseid) ||
        //            (e.Session != null && e.Session.CourseId == courseid)
        //        )
        //        .Select(e => new AllExamDto
        //        {
                    
        //            Title = e.Title,
        //            Type = e.Type,
        //            StartTime = e.StartTime,
        //            EndTime = e.EndTime,
        //            DurationMinutes = e.DurationMinutes,
                  
        //            NumberOfQuestion = _context.Questions.Count(q => q.ExamId == e.Id),
        //            ExamScore = _context.Questions
        //                            .Where(q => q.ExamId == e.Id)
        //                            .Sum(q => (int?)q.Score) ?? 0
        //        })
        //        .ToListAsync();

        //    return Ok(exams);
        //}

        [HttpPost("AddQuestion/{examid}")]
        public async Task<IActionResult> AddQuestion(int examid, [FromBody] AddQuestionDto dto)
        {
            var exam = await _context.Exams.FindAsync(examid);
            if (exam == null)
                return NotFound($"Exam with ID {examid} not found.");

            if (dto.Score < 0)
                return BadRequest("Score must be a non-negative number.");

            if (!Enum.IsDefined(typeof(QuestionType), dto.Type))
                return BadRequest("Invalid question type.");

            var question = new Question
            {
                Text = dto.Text,
                Type = dto.Type,
                Score = dto.Score,
                ExamId = exam.Id
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Question added successfully", questionid = question.Id });
        }
        [HttpPut("UpdateQuestion/{questionId}")]
        public async Task<IActionResult> UpdateQuestion(int questionId, [FromBody] AddQuestionDto dto)
        {
            var question = await _context.Questions.FindAsync(questionId);
            if (question == null)
                return NotFound($"Question with ID {questionId} not found.");

            if (dto.Score < 0)
                return BadRequest("Score must be a non-negative number.");

            if (!Enum.IsDefined(typeof(QuestionType), dto.Type))
                return BadRequest("Invalid question type.");

            // تحديث البيانات
            question.Text = dto.Text;
            question.Type = dto.Type;
            question.Score = dto.Score;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Question updated successfully", questionid = question.Id });
        }

        [HttpGet("Questions/{examid}")]
        public async Task<IActionResult> GetQuestions(int examid)
        {
            var exam = await _context.Exams.FindAsync(examid);
            if (exam == null)
                return NotFound($"Exam with ID {examid} not found.");

            var questions = await _context.Questions.Where(e => e.ExamId == examid).Select(e => new QuestionDto
            {
                Id= e.Id,
                Text = e.Text,
                Type = e.Type,
                Score = e.Score,
            }).ToListAsync();
            return Ok(questions);

            

        }
        [HttpPost("AddAnswer/{questionid}")]
        public async Task<IActionResult> AddAnswer(int questionid, [FromBody]AddAnswerDto dto)
        {
            var question = await _context.Questions.FindAsync(questionid);
            if (question == null)
                return NotFound($"Question with ID {questionid} not found.");

            var answer = new Answer
            {
                Text= dto.Text,
                IsCorrect=dto.IsCorrect,
                QuestionId= question.Id,
            };
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Answer added successfully", answerid = answer.Id });

        }
        [HttpPut("UpdateAnswer/{answerid}")]
        public async Task<IActionResult> UpdateAnswer(int answerid, [FromBody] AddAnswerDto dto)
        {
            var answer = await _context.Answers.FindAsync(answerid);
            if (answer == null)
                return NotFound($"Answer with ID {answerid} not found.");

            // تحديث البيانات
            answer.Text = dto.Text;
            answer.IsCorrect = dto.IsCorrect;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Answer updated successfully", answerid = answer.Id });
        }

        [HttpGet("Answers/{questionid}")]
        public async Task<IActionResult>GetAnswers(int questionid)
        {
            var question = await _context.Questions.FindAsync(questionid);
            if (question == null)
                return NotFound($"Question with ID {questionid} not found.");

            var answers = await _context.Answers.Where(a => a.QuestionId == questionid).Select(a => new AnswerDto
            {
                Id= a.Id,
                Text = a.Text,
                IsCorrect = a.IsCorrect,
            }).ToListAsync();
            return Ok(answers);

        }
        [HttpGet("ExamDetails/{examId}")]
        public async Task<IActionResult> GetExamDetails(int examId)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(e => e.Id == examId);

            if (exam == null)
                return NotFound($"Exam with ID {examId} not found.");

            var examDto = new ExamDetailsDto
            {
                Title = exam.Title,
                Type = exam.Type,
                DurationMinutes = exam.DurationMinutes,
                Questions = exam.Questions.Select(q => new QuestionWithAnswersDto
                {
                    Question = q.Text,
                    QuestionType = q.Type,
                    Score = q.Score,
                    Answers = q.Answers.Select(a => a.Text).ToList()
                }).ToList()
            };

            return Ok(examDto);
        }

        [HttpDelete("DeleteSession/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Videos)
                .Include(s => s.Attachments)
                .Include(s => s.Course)
                    .ThenInclude(c => c.Exams)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
                return NotFound($"Session with ID {id} not found.");

            // حذف الفيديوهات
            _context.Videos.RemoveRange(session.Videos);

            // حذف المرفقات
            _context.Attachments.RemoveRange(session.Attachments);

            // حذف الامتحانات المرتبطة بالسيشن فقط
            if (session.Course?.Exams != null)
            {
                var exams = session.Course.Exams.Where(e => e.SessionId == session.Id).ToList();

                foreach (var exam in exams)
                {
                    // جلب الأسئلة
                    var questions = await _context.Questions.Where(q => q.ExamId == exam.Id).ToListAsync();

                    foreach (var question in questions)
                    {
                        // حذف الإجابات المرتبطة بالسؤال
                        var answers = await _context.Answers.Where(a => a.QuestionId == question.Id).ToListAsync();
                        _context.Answers.RemoveRange(answers);
                    }

                    // حذف الأسئلة
                    _context.Questions.RemoveRange(questions);
                }

                // حذف الامتحانات
                _context.Exams.RemoveRange(exams);
            }

            // حذف السيشن نفسه
            _context.Sessions.Remove(session);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Session and all related data (videos, attachments, exams, questions, answers) deleted successfully." });
        }

        [HttpDelete("DeleteExam/{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
                return NotFound($"Exam with ID {id} not found.");

            foreach (var question in exam.Questions)
            {
                _context.Answers.RemoveRange(question.Answers);
            }

            _context.Questions.RemoveRange(exam.Questions);
            _context.Exams.Remove(exam);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Exam and its questions/answers deleted successfully" });
        }
        [HttpDelete("DeleteQuestion/{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound($"Question with ID {id} not found.");

            _context.Answers.RemoveRange(question.Answers);
            _context.Questions.Remove(question);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Question and its answers deleted successfully" });
        }
        [HttpDelete("DeleteAnswer/{id}")]
        public async Task<IActionResult> DeleteAnswer(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null)
                return NotFound($"Answer with ID {id} not found.");

            _context.Answers.Remove(answer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Answer deleted successfully" });
        }
        [HttpGet("AllStudentInCourse/{courseid}")]
        public async Task<IActionResult> GetAllStudentInCourse(int courseid)
        {
            var course = await _context.Courses.FindAsync(courseid);
            if (course == null)
                return NotFound($"Course with ID {courseid} not found.");

            var studentIds = await _context.Enrollments
                .Where(cu => cu.CourseId == courseid)
                .Select(cu => cu.StudentId)
                .ToListAsync();

            var students = _userManager.Users
                .Where(u => studentIds.Contains(u.Id) && u.Role == Role.Student)
                .Select(u => new AllStudentInCourseDto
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
                })
                .ToList();

            return Ok(students);
        }
        [HttpGet("TeacherProfile/{teacherid}")]
        public async Task<IActionResult>GetTeacherDetails(string teacherid)
        {
            var teacher = _userManager.Users.Where(u => u.Id == teacherid).
                Select(u => new AllTeacherDto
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
                }).FirstOrDefault();
            return Ok(teacher);
        }
        [HttpPut("UpdateTeacher/{teacherId}")]
        public async Task<IActionResult> UpdateTeacher(string teacherId, [FromForm] UpdateTeacherDto dto)
        {
            var teacher = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == teacherId);
            if (teacher == null)
                return NotFound("Teacher not found.");

            // تحديث البيانات
            teacher.FullName = dto.FullName;
            teacher.PhoneNumber = dto.PhoneNumber;
            teacher.SchoolName = dto.SchoolName;
            teacher.Bio = dto.Bio;
            teacher.DepartmentId = dto.DepartmentId;

            // تحديث الصورة لو فيه صورة جديدة
            if (dto.Image != null)
            {
                if (!IsImage(dto.Image))
                    return BadRequest(new { Message = "Only image files are allowed for profile photo." });
                var folderPath = Path.Combine(_env.WebRootPath, "TeacherImages");
                Directory.CreateDirectory(folderPath);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var fullPath = Path.Combine(folderPath, uniqueFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                teacher.ImagePath = "/TeacherImages/" + uniqueFileName;
            }

            var result = await _userManager.UpdateAsync(teacher);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Teacher updated successfully." });
        }

        [HttpPost("SetAllowedViews")]
        public async Task<IActionResult> SetAllowedViews([FromBody] SetAllowedViewsDto dto)
        {
            var video = await _context.Videos.FindAsync(dto.VideoId);
            if (video == null)
                return NotFound("Video not found");

            var students = await _context.Users
                .Where(u => u.Role == Role.Student) // أو أي شرط حسب العلاقة عندك
                .ToListAsync();

            foreach (var student in students)
            {
                var existingView = await _context.VideoViews
                    .FirstOrDefaultAsync(v => v.StudentId == student.Id && v.VideoId == dto.VideoId);

                if (existingView == null)
                {
                    var videoView = new VideoView
                    {
                        StudentId = student.Id,
                        VideoId = dto.VideoId,
                        AllowedViews = dto.AllowedViews,
                        ViewsCount = 0
                    };
                    _context.VideoViews.Add(videoView);
                }
                else
                {
                    existingView.AllowedViews = dto.AllowedViews;
                }
            }

            await _context.SaveChangesAsync();
            return Ok("Allowed views set successfully.");
        }
     
        [HttpGet("AllRequestsForExtensionViewsGroupedByCourse/{teacherid}")]
        public async Task<IActionResult> ViewAllRequestForExtensionViewsGroupedByCourse(string teacherid)
        {
            var data = await (
     from request in _context.ViewExtensionRequests
     join video in _context.Videos on request.VideoView.VideoId equals video.Id
     join session in _context.Sessions on video.SessionId equals session.Id
     join course in _context.Courses on session.CourseId equals course.Id
     join student in _context.Users on request.VideoView.StudentId equals student.Id
     where course.TeacherId == teacherid
     group new { request, video, session, course, student } by course.Title into g
     select new
     {
         CourseTitle = g.Key,
         Requests = g.Select(x => new
         {
             Id= x.request.Id,
             
             StudentName = x.student.FullName,
             VideoTitle = x.video.Title,
             Reason = x.request.Reason,
             Status = x.request.Status.ToString()
         }).ToList()
     }).ToListAsync();

            return Ok(data);

        }


        [HttpGet("RequestForExtensionViewsDetails/{requestid}")]
        public async Task<IActionResult> GetRequestForExtensionViewsDetails(int requestid)
        {
            var result = await (from request in _context.ViewExtensionRequests
                                join video in _context.Videos on request.VideoView.VideoId equals video.Id
                                join student in _context.Users on request.VideoView.StudentId equals student.Id
                                where request.Id == requestid
                                select new
                                {
                                    RequestId = request.Id,
                                    StudentId = student.Id,
                                    StudentName = student.FullName,
                                    VideoId = video.Id,
                                    VideoTitle = video.Title,
                                    SessionId = video.SessionId,
                                    Reason = request.Reason,
                                    Status = request.Status.ToString(),
                                   
                                }).FirstOrDefaultAsync();

            if (result == null)
                return NotFound($"Request with ID {requestid} not found.");

            return Ok(result);
        }
        [HttpPatch("ApproveRejectRequest/{requestid}")]
        public async Task<IActionResult> MakeApproveRejectRequest(int requestid, [FromBody] ViewExtensionStatusDto dto)
        {
            var request = await _context.ViewExtensionRequests
                             .FirstOrDefaultAsync(r => r.Id == requestid);

            if (request == null)
                return NotFound("Request not found");

            request.Status = dto.Status;

            if (dto.Status == Status.Approved)
            {
                // مثال: تزود عدد المشاهدات المسموح بها
                var userVideo = await _context.VideoViews
                                    .FirstOrDefaultAsync(uv => uv.StudentId == request.VideoView.StudentId && uv.VideoId == request.VideoView.VideoId);

                if (userVideo != null)
                {
                    userVideo.AllowedViews += dto.ExtraViews.Value;
                }
                else
                {
                    _context.VideoViews.Add(new VideoView
                    {
                        StudentId = request.VideoView.StudentId,
                        VideoId = request.VideoView.VideoId,
                        AllowedViews = dto.ExtraViews.Value
                    });
                
            }
            }

            await _context.SaveChangesAsync();

            return Ok("Request status updated successfully.");
        }
        [HttpGet("StudentsWithGrades/{instructorId}")]
        public async Task<IActionResult> GetStudentsWithGradesForInstructor(string instructorId)
        {
            var courses = await _context.Courses
                .Where(c => c.TeacherId == instructorId)
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .Include(c => c.Sessions)
                .ToListAsync();

            var result = new List<object>();

            foreach (var course in courses)
            {
                // هات كل الـ session Ids بتاعت الكورس
                var sessionIds = course.Sessions.Select(s => s.Id).ToList();

                // هات كل الامتحانات اللي تخص الـ sessions دي
                var examIds = await _context.Exams
                    .Where(e => sessionIds.Contains((int)e.SessionId))
                    .Select(e => e.Id)
                    .ToListAsync();

                foreach (var enrollment in course.Enrollments)
                {
                    var student = enrollment.Student;

                    var studentResults = await _context.StudentExamResults
                        .Where(r => r.StudentId == student.Id && examIds.Contains(r.ExamId))
                        .ToListAsync();

                    result.Add(new
                    {
                        Course = course.Title,
                        Student = new { student.Id, student.FullName },
                        Grades = studentResults.Select(r => new
                        {
                            r.ExamId,
                            r.TotalScore,
                            r.MaxScore,
                            r.SubmittedAt
                        })
                    });
                }
            }

            return Ok(result);
        }


        [HttpGet("teacher-retake-requests/{teacherId}")]
        public async Task<IActionResult> GetTeacherRetakeRequests(string teacherId)
        {
            // 1. هات كل الكورسات الخاصة بالمدرس
            var courseIds = await _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .Select(c => c.Id)
                .ToListAsync();

            // 2. هات كل السشنات اللي في الكورسات دي
            var sessionIds = await _context.Sessions
                .Where(s => courseIds.Contains(s.CourseId))
                .Select(s => s.Id)
                .ToListAsync();

            // 3. هات كل الامتحانات اللي في السشنات دي
            var examIds = await _context.Exams
                .Where(e => sessionIds.Contains((int)e.SessionId))
                .Select(e => e.Id)
                .ToListAsync();

            // 4. هات طلبات إعادة الامتحان اللي تخص الامتحانات دي
            var retakeRequests = await _context.ExamRetakeRequests
                .Where(r => examIds.Contains(r.ExamId))
                .Select(r => new
                {
                    r.Id,
                    r.ExamId,
                    ExamTitle = r.Exam.Title,
                    r.StudentId,
                    StudentName = r.Student.FullName,
                    r.Reason,
                    r.Status,
                    r.RequestDate
                })
                .ToListAsync();

            return Ok(retakeRequests);
        }
        [HttpPost("AddDepartMentRequest")]
       // [Authorize(Roles = "Teacher")] // أو أي دور تاني مسموح له
        public async Task<IActionResult> CreateRDepartMentRequestequest([FromBody] CreateDepartmentRequestDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.DepartmentName))
                return BadRequest("Department name is required.");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var request = new DepartmentRequest
            {
                DepartmentName = dto.DepartmentName.Trim(),
                RequestedByUserId = user.Id,
                Status = Status.Pending
            };

            _context.DepartmentRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Request submitted successfully." });
        }
        [HttpPut("ReviewExamRetakeRequest/{requestId}")]
        public async Task<IActionResult> ReviewExamRetakeRequest(int requestId, [FromQuery] Status newStatus)
        {
            var request = await _context.ExamRetakeRequests
                .Include(r => r.Student)
                .Include(r => r.Exam)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
                return NotFound("Request not found.");

            if (request.Status != Status.Pending)
                return BadRequest("This request has already been reviewed.");

            if (newStatus != Status.Approved && newStatus != Status.Rejected)
                return BadRequest("Invalid status. Only Approved or Rejected are allowed.");

            request.Status = newStatus;

            // ✅ لو اتوافق عليه، نعمل محاولة جديدة
            if (newStatus == Status.Approved)
            {
                // نجيب آخر محاولة علشان نحدد الرقم الجديد
                var lastAttempt = await _context.ExamAttempts
                    .Where(a => a.StudentId == request.StudentId && a.ExamId == request.ExamId)
                    .OrderByDescending(a => a.AttemptNumber)
                    .FirstOrDefaultAsync();

                int newAttemptNumber = lastAttempt != null ? lastAttempt.AttemptNumber + 1 : 1;

                var newAttempt = new ExamAttempt
                {
                    StudentId = request.StudentId,
                    ExamId = request.ExamId,
                    AttemptNumber = newAttemptNumber,
                    StartTime = DateTime.UtcNow
                };

                _context.ExamAttempts.Add(newAttempt);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Request has been {newStatus.ToString().ToLower()} successfully."
            });
        }

        //[HttpPost("approve-retake-request/{requestId}")]
        //public async Task<IActionResult> ApproveRetakeRequest(int requestId)
        //{
        //    // هات الطلب
        //    var request = await _context.ExamRetakeRequests
        //        .Include(r => r.Exam)
        //        .FirstOrDefaultAsync(r => r.Id == requestId);

        //    if (request == null)
        //        return NotFound("Request not found.");

        //    if (request.Status != Status.Pending)
        //        return BadRequest("Only pending requests can be approved.");

        //    // حدّث حالة الطلب
        //    request.Status = Status.Approved;

        //    // افتح محاولة جديدة (لو عندك جدول ExamAttempt مثلاً)
        //    var attempt = new Exam
        //    {
        //        StudentId = request.StudentId,
        //        ExamId = request.ExamId,
        //        StartTime = null, // لسه ما بدأش
        //        EndTime = null,
        //        IsSubmitted = false
        //    };
        //    _context.ExamAttempts.Add(attempt);

        //    // احفظ
        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Retake request approved and exam reopened for student." });
        //}
















    }
}
