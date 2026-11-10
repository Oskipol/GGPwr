using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/enrollments")]
[Authorize]

public class EnrollmentsController(EnrollmentsService services) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMine()
    {
        var result = await services.GetMineAsync(User.GetId());
        return Ok(result.Value);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateEnrollmentDTO dto)
    {
        var result = await services.CreateAsync(User.GetId(), dto);
        return result.Success
            ? StatusCode(201, result.Value)
            : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await services.DeleteAsync(User.GetId(), id);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }
}
