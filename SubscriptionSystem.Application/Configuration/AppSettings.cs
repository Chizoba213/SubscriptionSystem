namespace SubscriptionSystem.Application.Configuration
{
    public class AppSettings
    {
        public JwtSettings AppJwt { get; set; }

    }

    public class JwtSettings
    {
        public string Secret { get; set; }
        public int ExpiryMinutes { get; set; }
    }

}
