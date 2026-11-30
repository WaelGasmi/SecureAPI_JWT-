namespace SecureAPI_JWT.Helpers
{
    /// <summary>Paramètres de génération et de validation des jetons JWT (section "JWT" de appsettings.json).</summary>
    public class JWT
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public double DurationInDays { get; set; }
    }
}
