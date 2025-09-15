namespace E_Learning_PlatForm.Models
{
    public class UserDevice
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string DeviceId { get; set; } // تم توليده من الفرونت إند
        public string UserAgent { get; set; }
        public string IpAddress { get; set; }
        public DateTime LastUsed { get; set; }
    }
}
