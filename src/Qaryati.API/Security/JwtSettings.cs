namespace Qaryati.API.Security;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "Qaryati";

    public string Audience { get; set; } = "Qaryati.Client";

    public string Key { get; set; } = "";

    public int ExpirationMinutes { get; set; } = 30;
}
