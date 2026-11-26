using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

[Authorize]

[ApiController]
[Route("api/messages")]
public class MessagesController(MessagesService messages, IHubContext<MessagesHub> hub) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SendMessage(SendMessageDTO message)
    {
        var result = await messages.SendMessageAsync(message, User.GetId());
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });
        await hub.Clients
            .Users(result.Value!.SenderId.ToString(), result.Value.ReceiverId.ToString())
            .SendAsync("ReceiveMessage", result.Value);
        return StatusCode(201, result.Value);
    }
    [HttpGet("{postId:int, receiverId:int}")]
    public async Task<IActionResult> GetMessages(int postId, int receiverId)
    {
        var result = await messages.GetMessagesAsync(postId, receiverId, User.GetId());
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });
        return Ok(result.Value);
    }
    [HttpGet("{postId:int}/history/")]
    public async Task<IActionResult> GetMessagesHistory(int postId, int receiverId)
    {
        var result = await messages.GetMessagesHistoryAsync(postId, receiverId, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
}