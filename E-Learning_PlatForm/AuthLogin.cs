using System.ComponentModel.DataAnnotations;

namespace E_Learning_PlatForm
{
    public class AuthLogin
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
