using WepApi.Services;
using Microsoft.Extensions.Caching.Memory;

const string email = "test@example.invalid";
var password = Guid.NewGuid().ToString();
var hash = AccountPassword.Hash(email, password);
void Check(bool valid)
{
    if (!valid) throw new Exception("Password contract failed");
}
Check(hash != password && hash != AccountPassword.Hash(email, password));
Check(AccountPassword.Verify(email, hash, password, out var current) && current == null);
Check(!AccountPassword.Verify(email, hash, hash, out _));
Check(!AccountPassword.Verify(email, hash, "wrong", out _));
Check(!AccountPassword.Verify(email, "identity-v3:!", "identity-v3:!", out _));
Check(!AccountPassword.Verify(email, password, "wrong", out var wrong) && wrong == null);
Check(AccountPassword.Verify(email, password, password, out var upgraded) && upgraded != null);
Check(AccountPassword.Verify(email, upgraded!, password, out _));
using var cache = new MemoryCache(new MemoryCacheOptions());
var store = new AccessStore(cache, TimeProvider.System);
var oldSession = store.Issue(email, "Student", 1);
var reset = store.Begin(email, "reset")!;
Check(!store.Consume(email, reset));
Check(store.Consume(email, reset, "reset"));
Check(!store.Consume(email, reset, "reset"));
store.RevokeAll(email);
Check(store.Find(oldSession) == null);
var updatedSession = store.Issue(email, "Student", 1);
Check(store.Find(updatedSession) != null);
Console.WriteLine("Password and password-recovery checks passed");
