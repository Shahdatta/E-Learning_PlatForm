using E_Learning_PlatForm.Models;

namespace E_Learning_PlatForm.Dto
{
    public class AllVideosDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string FileName { get; set; }



        public VideoType Type { get; set; }

        public TimeSpan Duration { get; set; }
    }
}
