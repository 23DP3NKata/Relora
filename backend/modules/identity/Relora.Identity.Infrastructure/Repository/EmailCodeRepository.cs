using Relora.Identity.Application.Interfaces;
using Relora.Identity.Domain;
using Relora.Persistance;

using Microsoft.EntityFrameworkCore;

namespace Relora.Identity.Infrastructure.Repository;

public sealed class EmailCodeRepository(ReloraDbContext context) : IEmailCodeRepository
{
    private readonly ReloraDbContext _context = context;

    public async Task ReplaceAsync(EmailCode code)
    {
        var old = await _context.EmailCodes
            .Where(x => x.Email == code.Email && x.Purpose == code.Purpose)
            .ToListAsync();

        _context.EmailCodes.RemoveRange(old);
        _context.EmailCodes.Add(code);
        await _context.SaveChangesAsync();
    }

    public Task<EmailCode?> GetByEmailAsync(string email, string purpose)
    {
        return _context.EmailCodes.FirstOrDefaultAsync(x => x.Email == email && x.Purpose == purpose);
    }

    public Task<EmailCode?> GetByHashAsync(string codeHash, string purpose)
    {
        return _context.EmailCodes.FirstOrDefaultAsync(x => x.CodeHash == codeHash && x.Purpose == purpose);
    }

    public Task SaveAsync(EmailCode code)
    {
        _context.EmailCodes.Update(code);
        return _context.SaveChangesAsync();
    }

    public Task DeleteAsync(EmailCode code)
    {
        _context.EmailCodes.Remove(code);
        return _context.SaveChangesAsync();
    }
}
