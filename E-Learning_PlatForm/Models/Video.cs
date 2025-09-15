using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Learning_PlatForm.Models
{
    public enum VideoType
    {
        Intro,         // مقدمة للكورس أو للمحتوى
        Lecture,       // المحاضرات الأساسية
        Tutorial,      // شرح عملي / تطبيقي
        Solution,      // حل التمرين
        Summary,       // ملخص الشابتر أو المحاضرة
        Announcement,  // إعلان أو توجيه من المحاضر
        Bonus,         // محتوى إضافي أو اختياري
        Review,        // مراجعة نهائية
        ExamGuide,      // شرح أو إرشاد للاختبار
        Other
    }

    public class Video
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; } 
        public VideoType Type { get; set; }
        public TimeSpan Duration { get; set; }

        public int SessionId { get; set; }
        public Session Session { get; set; }
    }
}
