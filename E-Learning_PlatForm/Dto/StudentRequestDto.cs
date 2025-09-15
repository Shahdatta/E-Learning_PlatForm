using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class StudentRequestDto
    {
      public string StudentId { get; set; }
        public string? PaymentReference { get; set; } // رقم عملية الدفع
        public PaymentMethod PaymentMethod { get; set; } // مثلاً: Visa, Fawry, VodafoneCash
        public IFormFile ScreenShot { get; set; }
    }
}
