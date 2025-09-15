namespace E_Learning_PlatForm
{
    public class AuthModel
    {
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Id { get; set; }
        public List<string> Roles { get; set; }
        public string Token { get; set; }
        public DateTime Expireon { get; set; }
    }
}
