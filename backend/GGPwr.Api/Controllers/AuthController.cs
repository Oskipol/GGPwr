using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]")]
public class AuthController(AuthService auth) : ControllerBase
{
    private void SetAuthCookie(string token) => Response.Cookies.Append("access_token", token, new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddDays(7),
    });
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO req)
    {
        var result = await auth.RegisterAsync(req);
        return result.Success ? StatusCode(201, new { message = "Check your email address" }) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("verify")]
    public async Task<IActionResult> Verify([FromQuery] string token)
    {
        var result = await auth.VerifyEmailAsync(token);
        return Redirect(result.Success ? "/login?verified=1" : "/login?verified=0");
    }
    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResedVerification(ResendDTO req)
    {
        var result = await auth.ResendVerificationAsync(req);
        return result.Success ? Ok(new { message = "Check your email address" }) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var result = await auth.LoginAsync(dto);
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });

        SetAuthCookie(result.Value!.Token);
        return Ok(result.Value.User);
    }
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("access_token");
        return NoContent();
    }
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await auth.GetMeAsync(userId);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordDTO dto)
    {
        await auth.ForgetPasswordAsync(dto);
        return Ok(new { message = "If an account with this email exists, we sent a reset link" });
    }
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDTO dto)
    {
        var result = await auth.ResetPassword(dto);
        return result.Success ? Ok(new { message = "Password changed" }) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin(GoogleLoginDTO dto)
    {
        var result = await auth.GoogleLoginAsync(dto);
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });
        SetAuthCookie(result.Value!.Token);

        return Ok(result.Value.User);
    }
}