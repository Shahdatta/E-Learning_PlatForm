namespace E_Learning_PlatForm.Models
{
    public class VideoView
    {
        public int Id { get; set; }

        public string StudentId { get; set; }
        public User Student { get; set; }

        public int VideoId { get; set; }
        public Video Video { get; set; }

        public int ViewsCount { get; set; }

        public int AllowedViews { get; set; }

        public ICollection<ViewExtensionRequest> ExtensionRequests { get; set; }
    }

}
