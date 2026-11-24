using GGPwr.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/exchanges")]
[Authorize]
public class ExchangesController(ExchangeService exchanges) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Propose(CreateExchangeDTO dto)
    {
        var result = await exchanges.ProposeAsync(User.GetId(), dto);
        if (!result.Success && result.Error == "collision") return Conflict(new { code = "collision", message = "This group collides with your timetable. Send again with confirmCollision = true to continue" });
        return result.Success ? StatusCode(201, result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("{id:int}/accept")]
    public async Task<IActionResult> Accept(int id, [FromQuery] bool confirmCollision = false)
    {
        var result = await exchanges.acceptAsync(id, User.GetId(), confirmCollision);
        if (!result.Success && result.Error == "collision") return Conflict(new { code = "collision", message = "This group collides with your timetable. Send again with confirmCollision=true to continue" });
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var result = await exchanges.rejectAsync(id, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await exchanges.cancelAsync(id, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("me")]
    public async Task<IActionResult> GetMine()
    {
        var result = await exchanges.getMineAsync(User.GetId());
        return Ok(result.Value);
    }
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await exchanges.completeAsync(id, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("{id:int}/request")]
    public async Task<IActionResult> Request(int id)
    {
        var result = await exchanges.requestAsync(id, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }

}