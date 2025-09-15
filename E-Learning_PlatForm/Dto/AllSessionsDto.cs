namespace E_Learning_PlatForm.Dto
{
    public class AllSessionsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }

        public int Order { get; set; }
        public DateTime? PublishDate { get; set; }
    }
}
