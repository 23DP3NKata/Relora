namespace Relora.Identity.Domain;

// One-time code for email verification at registration or a password reset link token
public class EmailCode
{
    public const string RegisterPurpose = "register";
    public const string ResetPurpose = "reset";

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string Purpose { get; private set; } = null!;
    public string CodeHash { get; private set; } = null!;

    // Registration data is kept here until the email is confirmed
    public string? Username { get; private set; }
    public string? PasswordHash { get; private set; }

    public int Attempts { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    private EmailCode() { }

    public EmailCode(string email, string purpose, string codeHash, DateTime expiresAtUtc, string? username = null, string? passwordHash = null)
    {
        Id = Guid.NewGuid();
        Email = email;
        Purpose = purpose;
        CodeHash = codeHash;
        Username = username;
        PasswordHash = passwordHash;
        CreatedAtUtc = DateTime.UtcNow;
        ExpiresAtUtc = expiresAtUtc;
    }

    public void AddAttempt()
    {
        Attempts++;
    }
}
