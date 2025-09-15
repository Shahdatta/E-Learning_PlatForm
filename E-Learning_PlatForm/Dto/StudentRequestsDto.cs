using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class StudentRequestsDto
    {
       public int RequestId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PaymentReference { get; set; } // رقم عملية الدفع
        public string PaymentMethod { get; set; }
        public decimal CoursePrice { get; set; }
        public string ScreenShotUrl { get; set; }
        public Status status { get; set; }

    }
}
