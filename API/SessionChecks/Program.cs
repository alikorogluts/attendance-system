using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WepApi.Context;
using WepApi.Entities;
using WepApi.Services;

var clock = new TestClock();
var inbox = new Mailbox();
var dbName = Guid.NewGuid().ToString();
await using var app = new WebApplicationFactory<WepApi.Controllers.AcountController>()
    .WithWebHostBuilder(builder => builder.UseContentRoot(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "WebApplication1"))).ConfigureServices(services =>
    {
        services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
        services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddSingleton<ICodeMailer>(inbox);
        services.AddSingleton<TimeProvider>(clock);
    }));
using var client = app.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
const string account = "/api/Acount/";
const string teacher = "/api/Teacher/";
const string email = "teacher@artvin.edu.tr";
const string other = "other@artvin.edu.tr";
var password = Guid.NewGuid().ToString();
void Check(bool success, string label)
{
    if (!success) throw new InvalidOperationException(label);
}
var access = app.Services.GetRequiredService<AccessStore>();
var expired = access.Begin(email)!;
clock.Advance(TimeSpan.FromMinutes(6));
Check(!access.Consume(email, expired), "Expired code accepted");
var limited = access.Begin(email)!;
for (int i = 0; i < 5; i++) Check(!access.Consume(email, "000000"), "Wrong code accepted");
Check(!access.Consume(email, limited), "Attempt limit");
clock.Advance(TimeSpan.FromMinutes(2));
Check((await client.GetAsync(account + "CheckSession?email=" + email)).StatusCode == HttpStatusCode.Unauthorized, "Email-only session");
Check((await client.GetAsync(teacher + "GetLesson?email=" + email)).StatusCode == HttpStatusCode.Unauthorized, "Missing auth");
var sent = await client.PostAsJsonAsync(account + "SendCode", new { email });
var body = await sent.Content.ReadAsStringAsync();
Check(sent.IsSuccessStatusCode && inbox.Code.Length == 6 && !body.Contains(inbox.Code), "Mail transport");
Check((await client.PostAsJsonAsync(account + "SendCode", new { email })).StatusCode == HttpStatusCode.TooManyRequests, "Cooldown");
Task<HttpResponseMessage> Register(string code) =>
    client.PostAsJsonAsync(account + "Register", new { email, password, fullName = "Test Teacher", code });
Check((await Register("000000")).StatusCode == HttpStatusCode.BadRequest, "Wrong code");
Check((await Register(inbox.Code)).IsSuccessStatusCode, "Register");
Check(!access.Consume(email, inbox.Code), "Code replay");
var login = await client.PostAsJsonAsync(account + "Login", new { email, password });
login.EnsureSuccessStatusCode();
var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
Check((await client.GetAsync(account + "CheckSession")).IsSuccessStatusCode, "Session");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var owner = db.Teachers.Single();
    Check(owner.Password != password, "Plaintext stored");
    var second = new Teacher { Email = other, FullName = "Other" };
    db.Add(second);
    db.Add(new Lesson { Teacher = second, Name = "Private" });
    db.Add(new Lesson { Teacher = owner, Name = "Accessible", UniqueCode = "DEMO23" });
    db.SaveChanges();
}
var lessons = await client.GetStringAsync(teacher + "GetLesson?email=" + other);
Check(lessons.Contains("Accessible") && !lessons.Contains("Private"), "Ownership");
Check((await client.PostAsync(account + "Logout", null)).IsSuccessStatusCode, "Logout");
Check((await client.GetAsync(account + "CheckSession")).StatusCode == HttpStatusCode.Unauthorized, "Revocation");
client.DefaultRequestHeaders.Authorization = null;
clock.Advance(TimeSpan.FromMinutes(2));
var activeSession = access.Issue(email, "Teacher", 1);
var resetRequest = await client.PostAsJsonAsync(account + "ForgetPassword", new { email });
Check(resetRequest.IsSuccessStatusCode, "Reset request");
var resetCode = inbox.Code;
Check(!(await resetRequest.Content.ReadAsStringAsync()).Contains(resetCode), "Reset code exposed");
Check(!access.Consume(email, resetCode), "Reset code used for registration");
string newPassword = Guid.NewGuid().ToString();
var reset = new { email, code = resetCode, newPassword };
Check((await client.PostAsJsonAsync(account + "ResetPassword", reset)).IsSuccessStatusCode, "Reset");
Check(access.Find(activeSession) == null, "Existing session survived reset");
Check((await client.PostAsJsonAsync(account + "ResetPassword", reset)).StatusCode == HttpStatusCode.BadRequest, "Reset replay");
Check((await client.PostAsJsonAsync(account + "Login", new { email, password })).StatusCode == HttpStatusCode.Unauthorized, "Old password");
Check((await client.PostAsJsonAsync(account + "Login", new { email, password = newPassword })).IsSuccessStatusCode, "New password");
const string studentApi = "/api/Student/";
var student = access.Issue("1@ogrenci.artvin.edu.tr", "Student", 1);
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", student);
Check((await client.GetAsync(teacher + "GetLesson?email=" + email)).StatusCode == HttpStatusCode.Forbidden, "Student role");
var join = new { uniqueCode = "demo23", studentId = 99 };
var registered = await client.PostAsJsonAsync(studentApi + "RegisterLesson", join);
registered.EnsureSuccessStatusCode();
int enrollmentId = (await registered.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("studentLessonId").GetInt32();
Check((await client.PostAsJsonAsync(studentApi + "RegisterLesson", join)).StatusCode == HttpStatusCode.Conflict, "Duplicate enrollment");
Check((await client.GetStringAsync(studentApi + "GetMyLesson")).Contains("Accessible"), "Student enrollment");
var details = studentApi + "GetStudentMyLessonDetails?studentLessonId=" + enrollmentId;
Check((await client.GetAsync(details)).IsSuccessStatusCode, "Own attendance");
var secondStudent = access.Issue("2@ogrenci.artvin.edu.tr", "Student", 2);
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secondStudent);
Check((await client.GetAsync(details)).StatusCode == HttpStatusCode.NotFound, "Other student's attendance");
Check((await client.GetStringAsync(studentApi + "GetMyLesson?studentId=1")) == "[]", "Spoofed student id");
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", student);
clock.Advance(TimeSpan.FromHours(9));
Check(access.Find(student) == null, "Session expiration");
Console.WriteLine("Session, registration, roles and ownership checks passed.");

sealed class TestClock : TimeProvider
{
    private DateTimeOffset now = DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow() => now;
    public void Advance(TimeSpan delta) => now += delta;
}
sealed class Mailbox : ICodeMailer
{
    public string Code { get; private set; } = "";
    public Task Send(string email, string code, CancellationToken token)
    {
        Code = code;
        return Task.CompletedTask;
    }
}
