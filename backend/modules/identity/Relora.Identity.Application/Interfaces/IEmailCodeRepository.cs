using Relora.Identity.Domain;

namespace Relora.Identity.Application.Interfaces;

public interface IEmailCodeRepository
{
    // Removes old codes of this email and purpose, then saves the new one
    Task ReplaceAsync(EmailCode code);
    Task<EmailCode?> GetByEmailAsync(string email, string purpose);
    Task<EmailCode?> GetByHashAsync(string codeHash, string purpose);
    Task SaveAsync(EmailCode code);
    Task DeleteAsync(EmailCode code);
}
