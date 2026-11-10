


using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using GGPwr.Api.Data;
using Google.Apis.Auth;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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
    public async Task<Result> ResendVerificationAsync(ResendDTO req)
    {
        var mail = req.Email.Trim().ToLower();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == mail);
        if (user is not null && user.EmailVerifiedAt is null)
        {
            var baseUrl = config["App:BaseUrl"] ?? throw new InvalidOperationException("No App:BaseUrl");
            var token = verifyProtector.Protect(user.Id.ToString(), TimeSpan.FromHours(24));
            var link = $"{baseUrl}/api/auth/verify?token={Uri.EscapeDataString(token)}";
            await mailSender.SendAsync(user.Email, "Confirm your GG Pwr Account", $"Hello {user.FirstName}! Click, to activate your account: {link}");
        }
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

    private string GenerateJwtToken(User user)
    {
        var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("No Jwt:Key");
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken
        (
            claims: new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role.ToString())
            },
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), SecurityAlgorithms.HmacSha256Signature)
        );
        return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(tokenHandler);
    }
    public async Task<Result<AuthResponse>> LoginAsync(LoginDTO dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null || user.PasswordHash is null || hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed) return Result<AuthResponse>.Fail("Wrong email or password", 401);
        if (user.EmailVerifiedAt is null) return Result<AuthResponse>.Fail("Confirm your email first", 403);
        if (!user.IsActive) return Result<AuthResponse>.Fail("Your account is banned", 403);
        var token = GenerateJwtToken(user);
        var userDTO = new UserDTO(user.Id, user.Email, user.FirstName, user.LastName, user.StudentNumber, user.Role.ToString());
        return Result<AuthResponse>.Ok(new AuthResponse(token, userDTO));
    }
    public async Task<Result<UserDTO>> GetMeAsync(int Id)
    {
        var user = await db.Users.FindAsync(Id);
        if (user is null || !user.IsActive) return Result<UserDTO>.Fail("Unauthorized", 401);
        return Result<UserDTO>.Ok(new UserDTO(user.Id, user.Email, user.FirstName, user.LastName, user.StudentNumber, user.Role.ToString()));
    }
    public async Task<Result> ForgetPasswordAsync(ForgetPasswordDTO dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is not null && user.IsActive && user.EmailVerifiedAt is not null)
        {
            var baseUrl = config["App:BaseUrl"] ?? throw new InvalidOperationException("No BaseUrl");
            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            user.PasswordResetTokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
            user.PasswordResetExpiresAt = DateTime.UtcNow.AddHours(1);
            await db.SaveChangesAsync();
            var link = $"{baseUrl}/reset-password?token={token}";
            await mailSender.SendAsync(user.Email, "Reset your GG Pwr password",
            $"Hello {user.FirstName}! Click to set a new password (valid 1 hour): {link}");

        }
        return Result.Ok();
    }
    public async Task<Result> ResetPassword(ResetPasswordDTO dto)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dto.Token)));
        var user = await db.Users.FirstOrDefaultAsync(u => u.PasswordResetTokenHash == hash);
        if (user is null || user.PasswordResetExpiresAt < DateTime.UtcNow) return Result.Fail("Your link is incorrect or expired");
        var hashedPassword = hasher.HashPassword(user, dto.NewPassword);
        user.PasswordHash = hashedPassword;
        user.PasswordResetExpiresAt = null;
        user.PasswordResetTokenHash = null;
        user.UpdatedAt = DateTime.UtcNow;
        user.FailedLoginCount = 0;
        user.LockedUntil = null;
        await db.SaveChangesAsync();
        return Result.Ok();
    }
    public async Task<Result<AuthResponse>> GoogleLoginAsync(GoogleLoginDTO dto)
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(dto.GoogleId, new GoogleJsonWebSignature.ValidationSettings { Audience = [config["Google:ClientId"]!] });
        }
        catch (InvalidJwtException)
        {
            return Result<AuthResponse>.Fail("Invalid Google token", 401);
        }
        if (payload.HostedDomain != "student.pwr.edu.pl" || !payload.EmailVerified) return Result<AuthResponse>.Fail("Invalid mail", 403);
        var user = await db.Users.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);

        if (user is null) user = await db.Users.FirstOrDefaultAsync(u => u.Email == payload.Email.Trim().ToLower());
        if (user is not null)
        {
            user.GoogleId = payload.Subject;
            user.EmailVerifiedAt ??= DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var index = payload.Email.Trim().ToLower().Split("@")[0];
            if (index.Length != 6 || !index.All(char.IsDigit)) return Result<AuthResponse>.Fail("Invalid student email", 403);
            user = new User
            {
                Email = payload.Email.Trim().ToLower(),
                GoogleId = payload.Subject,
                FirstName = payload.GivenName ?? "",
                LastName = payload.FamilyName ?? "",
                StudentNumber = index,
                EmailVerifiedAt = DateTime.UtcNow
            };
            db.Users.Add(user);
        }
        await db.SaveChangesAsync();
        if (!user.IsActive) return Result<AuthResponse>.Fail("Account is banned", 403);
        var token = GenerateJwtToken(user);
        var userDTO = new UserDTO(user.Id, user.Email, user.FirstName, user.LastName, user.StudentNumber, user.Role.ToString());
        return Result<AuthResponse>.Ok(new AuthResponse(token, userDTO));
    }
}