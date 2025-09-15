using E_Learning_PlatForm.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Learning_PlatForm.Models
{
    public class Attachment
    {
        public int Id { get; set; }

      
        public int? SessionId { get; set; } // إذا كان المرفق مرتبط بجلسة معينة

        public string FileName { get; set; }

        public string FileType { get; set; } // "video", "pdf", "image", etc.

        public string Url { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        [ForeignKey("SessionId")]
        public Session? Session { get; set; }
    }
}
