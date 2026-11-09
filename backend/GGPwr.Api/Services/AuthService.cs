


using GGPwr.Api.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

public class AuthService(
    AppDbContext db,
    IPasswordHasher<User> hasher,
    IDataProtectionProvider dataProtection,
    SmtpMailSender mailSender,
    IConfiguration config)
{
    private readonly ITimeLimitedDataProtector verifyProtector = dataProtection.CreateProtector("email-verify").ToTimeLimitedDataProtector();

    public async Task<Result> RegisterAsync(RegisterDTO req)
    {
        var email = req.Email.Trim().ToLower();
        var index = email.Split("@")[0];
        if (!email.EndsWith("@student.pwr.edu.pl") || index.Length != 6 || !index.All(char.IsDigit))
            return Result.Fail("Use student Pwr email, e.g. 123456@student.pwr.edu.pl");

        if (await db.Users.AnyAsync(u => u.Email == email))
            return Result.Fail("Account with this emial already exists", 409);
        var user = new User
        {
            Email = email,
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            StudentNumber = index
        };
        user.PasswordHash = hasher.HashPassword(user, req.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var baseUrl = config["App:BaseUrl"] ?? throw new InvalidOperationException("No App:BaseUrl");
        var token = verifyProtector.Protect(user.Id.ToString(), TimeSpan.FromHours(24));
        var link = $"{baseUrl}/api/auth/verify?token={Uri.EscapeDataString(token)}";
        await mailSender.SendAsync(user.Email, "Confirm your GG Pwr Account", $"Hello {user.FirstName}! Click, to activate your account: {link}");
        return Result.Ok();
    }

    public async Task<Result> VerifyEmailAsync(string token)
    {
        string userId;
        try
        {
            userId = verifyProtector.Unprotect(token);
        }
        catch
        {
            return Result.Fail("Link is incorrect or it has expired");
        }
        var user = await db.Users.FindAsync(int.Parse(userId));
        if (user is null)
        {
            return Result.Fail("This account doesn't exist", 404);
        }
        user.EmailVerifiedAt ??= DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Result.Ok();
    }
}