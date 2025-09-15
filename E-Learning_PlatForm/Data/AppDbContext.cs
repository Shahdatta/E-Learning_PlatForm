using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using E_Learning_PlatForm.Models;
using E_Learning_PlatForm.Models;
namespace E_Learning_PlatForm.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<EnrollmentRequest> EnrollmentRequests { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<StudentExamResult> StudentExamResults { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<VideoView> VideoViews { get; set; }
        public DbSet<ViewExtensionRequest> ViewExtensionRequests { get; set; }
        public DbSet<ExamRetakeRequest> ExamRetakeRequests  { get; set; }
        public DbSet<DepartmentRequest> DepartmentRequests { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Session - Course
            modelBuilder.Entity<Session>()
                .HasOne<Course>(s => s.Course)
                .WithMany(c => c.Sessions)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Exam - Course
          

            // Exam - Session (nullable)
            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Session)
                .WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attachment - Course
           

            // Attachment - Session
            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.Session)
                .WithMany(s => s.Attachments)
                .HasForeignKey(a => a.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Video - Course
          

            // Video - Session
            modelBuilder.Entity<Video>()
                .HasOne(v => v.Session)
                .WithMany(s => s.Videos)
                .HasForeignKey(v => v.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Question - Exam
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Exam)
                .WithMany(e => e.Questions)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // Answer - Question
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // StudentAnswer - Composite Key
            modelBuilder.Entity<StudentAnswer>()
                .HasKey(sa => new { sa.StudentId, sa.QuestionId });

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Student)
                .WithMany(u => u.Answers)
                .HasForeignKey(sa => sa.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Question)
                .WithMany()
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // StudentExamResult - Composite Key
            modelBuilder.Entity<StudentExamResult>()
                .HasKey(se => new { se.StudentId, se.ExamId });

            modelBuilder.Entity<StudentExamResult>()
                .HasOne(se => se.Student)
                .WithMany(u => u.ExamResults)
                .HasForeignKey(se => se.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentExamResult>()
                .HasOne(se => se.Exam)
                .WithMany()
                .HasForeignKey(se => se.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment - Composite Key
            modelBuilder.Entity<Enrollment>()
      .HasKey(e => e.Id); // مفتاح أساسي

            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique(); // تأكد إن الطالب مش هيسجل نفس الكورس مرتين

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany()
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            // خليه Cascade لو حابب
            modelBuilder.Entity<EnrollmentRequest>()
    .HasOne(e => e.Course)
    .WithMany(c => c.EnrollmentRequests)
    .HasForeignKey(e => e.CourseId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EnrollmentRequest>()
        .HasOne(er => er.Course)
        .WithMany(c => c.EnrollmentRequests)
        .HasForeignKey(er => er.CourseId)
        .OnDelete(DeleteBehavior.Restrict); // أو SetNull

            // Enrollment → Course
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
           .HasOne(u => u.Department)
           .WithMany(d => d.Users)
           .HasForeignKey(u => u.DepartmentId)
           .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VideoView>()
         .HasOne(v => v.Student)
         .WithMany()
         .HasForeignKey(v => v.StudentId)
         .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VideoView>()
                .HasOne(v => v.Video)
                .WithMany()
                .HasForeignKey(v => v.VideoId)
                .OnDelete(DeleteBehavior.Cascade);

            // === ViewExtensionRequest ===
            modelBuilder.Entity<ViewExtensionRequest>()
     .HasKey(r => r.Id);

            modelBuilder.Entity<ViewExtensionRequest>()
                .HasOne(r => r.VideoView)
                .WithMany(v => v.ExtensionRequests)
                .HasForeignKey(r => r.VideoViewId)
                .OnDelete(DeleteBehavior.Cascade); // أو Restrict حسب اللي تحبيه


            // === ExamRetakeRequest ===
            modelBuilder.Entity<ExamRetakeRequest>()
                .HasOne(r => r.Student)
                .WithMany()
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamRetakeRequest>()
                .HasOne(r => r.Exam)
                .WithMany()
                .HasForeignKey(r => r.ExamId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }

    }

    
