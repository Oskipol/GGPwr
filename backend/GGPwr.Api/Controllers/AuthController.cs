using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]")]
public class AuthController(AuthService auth) : ControllerBase
{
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
}