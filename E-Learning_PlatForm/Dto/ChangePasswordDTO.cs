using System.ComponentModel.DataAnnotations;

namespace E_Learning_PlatForm.Dto
{
    public class ChangePasswordDTO
    {
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }



        [DataType(DataType.Password)]
        public string NewPassword { get; set; }


        [DataType(DataType.Password)]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
    }
}
