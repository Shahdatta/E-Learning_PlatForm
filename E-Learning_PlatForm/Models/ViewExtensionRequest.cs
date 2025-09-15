namespace E_Learning_PlatForm.Models
{
    
    public class ViewExtensionRequest
    {
        public int Id { get; set; }

        public int VideoViewId { get; set; }
        public VideoView VideoView { get; set; }

        public string Reason { get; set; }

        public Status Status { get; set; } // Pending, Approved, Rejected

    }
}
