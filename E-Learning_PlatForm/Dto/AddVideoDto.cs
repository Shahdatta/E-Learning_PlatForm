using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class AddVideoDto
    {
        public string Title { get; set; }

        public IFormFile Video { get; set; }



        public VideoType Type { get; set; } 

        public TimeSpan Duration { get; set; }
      
    }
}
