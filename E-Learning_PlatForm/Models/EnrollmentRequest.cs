namespace E_Learning_PlatForm.Models
{
    public enum Status { Pending, Approved, Rejected }
    public enum PaymentMethod { Visa, Fawry, VodafoneCash,InstaPay }
    public class EnrollmentRequest
    {
        public int Id { get; set; } 

        public string StudentId { get; set; } 

        public int CourseId { get; set; } 

        public string? PaymentReference { get; set; } 
        public string ScreenShotPath { get; set; }

        public Status Status { get; set; } 

     
        public PaymentMethod PaymentMethod { get; set; } // مثلاً: Visa, Fawry, VodafoneCash

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties (اختياري)
        public User Student { get; set; }

        public Course Course { get; set; }
    }

}
