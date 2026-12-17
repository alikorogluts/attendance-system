using WepApi.Services;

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
Console.WriteLine("Password checks passed");
