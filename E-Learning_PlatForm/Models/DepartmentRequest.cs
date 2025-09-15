namespace E_Learning_PlatForm.Models
{
    public class DepartmentRequest
    {
        public int Id { get; set; }

        public string RequestedByUserId { get; set; }
        public User RequestedByUser { get; set; }

        public string DepartmentName { get; set; }

        public Status Status { get; set; } = Status.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    }
}
