namespace Configuration.Options
{
    public class JwtOptions
    {
        public const string Position ="JwtOptions";
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string IssuerSigningKey { get; set; }
        public string Audience { get; set; }
        public int ExpirationMinutes { get; set; }
        public bool ValidateIssuer { get; set; } = true;
        public bool ValidateAudience { get; set; } = true;
        public bool ValidateLifetime { get; set; } = true;
        public bool RequireExpirationTime { get; set; } 
    }
}