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
}