namespace RMS.Blazor.Services;

public class AuthSession
{
    public string? AccessToken { get; private set; }

    public string? Email { get; private set; }

    public string? Role { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrEmpty(AccessToken)
        && DateTimeOffset.UtcNow < ExpiresAt;

    public void SetSession(
        string token,
        string email,
        string role,
        DateTimeOffset expiresAt)
    {
        AccessToken = token;
        Email = email;
        Role = role;
        ExpiresAt = expiresAt;
    }

    public void Logout()
    {
        AccessToken = null;
        Email = null;
        Role = null;
        ExpiresAt = default;
    }
}