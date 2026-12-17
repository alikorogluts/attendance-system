using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;

namespace WepApi.Services;

public sealed record Session(string Email, string Role, int Id, DateTimeOffset Expires);

public sealed class AccessStore(IMemoryCache cache, TimeProvider clock)
{
    private sealed record Challenge(byte[] Digest, DateTimeOffset Expires, int Attempts);
    private readonly object gate = new();
    private static byte[] Digest(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
    private static string Key(string token) => "session:" + Convert.ToHexString(Digest(token));

    public string Issue(string email, string role, int id)
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var lifetime = TimeSpan.FromHours(8);
        cache.Set(Key(token), new Session(email, role, id, clock.GetUtcNow() + lifetime), lifetime);
        return token;
    }

    public Session? Find(string token) =>
        token.Length == 64 && cache.TryGetValue<Session>(Key(token), out var value)
        && value?.Expires > clock.GetUtcNow() ? value : null;
    public void Revoke(string token) => cache.Remove(Key(token));

    public string? Begin(string email)
    {
        lock (gate)
        {
            if (cache.TryGetValue<DateTimeOffset>("retry:" + email, out var until) && until > clock.GetUtcNow())
                return null;
            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            var lifetime = TimeSpan.FromMinutes(5);
            cache.Set("retry:" + email, clock.GetUtcNow().AddMinutes(1), TimeSpan.FromMinutes(1));
            cache.Set("code:" + email, new Challenge(Digest(code), clock.GetUtcNow() + lifetime, 5), lifetime);
            return code;
        }
    }

    public bool Consume(string email, string code)
    {
        lock (gate)
        {
            var key = "code:" + email;
            if (!cache.TryGetValue<Challenge>(key, out var current) || current is null) return false;
            var remaining = current.Expires - clock.GetUtcNow();
            cache.Remove(key);
            if (remaining <= TimeSpan.Zero) return false;
            if (CryptographicOperations.FixedTimeEquals(current.Digest, Digest(code))) return true;
            if (current.Attempts > 1)
                cache.Set(key, current with { Attempts = current.Attempts - 1 }, remaining);
            return false;
        }
    }
}
