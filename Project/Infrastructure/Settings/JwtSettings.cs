namespace Project.Infrastructure.Settings;

/// <summary>
/// Strongly-typed model that maps to the <c>JwtSettings</c> section
/// in <c>appsettings.json</c>.
/// Registered as a singleton via <c>IOptions&lt;JwtSettings&gt;</c>.
/// </summary>
public class JwtSettings
{
    /// <summary>
    /// The symmetric signing key. Must be at least 32 characters in production.
    /// Store this in an environment variable or Azure Key Vault — never hard-code it.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The token issuer (typically the API base URL or name).</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>The expected audience of the token (typically the client app name).</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Lifetime of the access token in minutes.</summary>
    public int DurationInMinutes { get; set; } = 15;

    /// <summary>Lifetime of the refresh token in days.</summary>
    public int RefreshTokenExpiryDays { get; set; } = 7;
}
