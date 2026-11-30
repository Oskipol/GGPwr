using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Moderator,Admin")]
public class AdminController(AdminService admin) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] AdminUserFilterDTO filter)
    {
        var result = await admin.GetUsersAsync(filter);
        return Ok(result.Value);
    }

    [HttpPost("users/{id:int}/ban")]
    public async Task<IActionResult> Ban(int id)
    {
        var result = await admin.BanAsync(User.GetId(), User.IsInRole("Admin"), id);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }

    [HttpPost("users/{id:int}/unban")]
    public async Task<IActionResult> Unban(int id)
    {
        var result = await admin.UnbanAsync(id);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }

    [HttpPut("users/{id:int}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeRole(int id, ChangeRoleDTO dto)
    {
        var result = await admin.ChangeRoleAsync(User.GetId(), id, dto);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }

    [HttpDelete("posts/{id:int}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        var result = await admin.DeletePostAsync(id);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }
}