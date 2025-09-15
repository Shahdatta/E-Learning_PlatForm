namespace E_Learning_PlatForm.Helper
{
    public class Jwt
    {
        public string Key { get; set; }
        public string Issure { get; set; }

        public string Audience { get; set; }

        public double DurationDays { get; set; }
    }
}
