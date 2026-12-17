using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace WepApi.Services;

internal static class AccountPassword
{
    private const string Prefix = "identity-v3:";
    private static readonly PasswordHasher<string> Hasher = new(Options.Create(
        new PasswordHasherOptions { IterationCount = 210_000 }));

    internal static string Hash(string email, string password) =>
        Prefix + Hasher.HashPassword(email, password);

    internal static bool Verify(string email, string stored, string supplied, out string? upgrade)
    {
        upgrade = null;
        if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(supplied)) return false;
        if (stored.StartsWith(Prefix, StringComparison.Ordinal))
        {
            PasswordVerificationResult result;
            try
            {
                result = Hasher.VerifyHashedPassword(email, stored[Prefix.Length..], supplied);
            }
            catch (FormatException) { return false; }
            if (result == PasswordVerificationResult.Failed) return false;
            if (result == PasswordVerificationResult.Success) return true;
        }
        else
        {
            // Legacy records are upgraded only after exact verification.
            if (!CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(stored)),
                SHA256.HashData(Encoding.UTF8.GetBytes(supplied)))) return false;
        }
        upgrade = Hash(email, supplied);
        return true;
    }
}
