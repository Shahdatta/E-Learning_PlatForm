
    using System.ComponentModel.DataAnnotations.Schema;

    namespace E_Learning_PlatForm.Models
    {
        public class Session
        {
            public int Id { get; set; }

            public string Title { get; set; }

            public string Content { get; set; }

            public int Order { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishDate { get; set; }
        // public  bool IsDeleted { get; set; }

        public DateTime EndPublish { get; set; }
        public int CourseId { get; set; }

            [ForeignKey("CourseId")]
            public Course Course { get; set; }

           
            public ICollection<Video> Videos { get; set; }

           
            public ICollection<Attachment> Attachments { get; set; }
        public ICollection<Exam> Exams { get; set; }

        }
    }


