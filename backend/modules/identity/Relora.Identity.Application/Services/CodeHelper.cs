using System.Security.Cryptography;
using System.Text;

namespace Relora.Identity.Application.Services;

public static class CodeHelper
{
    // 6 digit code for email confirmation
    public static string NewShortCode()
    {
        return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    }

    // Long random token for the password reset link
    public static string NewLongToken()
    {
        return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
    }

    // Only the hash is stored in the database
    public static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
