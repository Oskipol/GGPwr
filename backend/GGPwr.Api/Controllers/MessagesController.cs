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
    [HttpGet("{postId:int}/history")]
    public async Task<IActionResult> GetMessagesHistory(int postId, [FromQuery] int? receiverId)
    {
        var result = await messages.GetMessagesHistoryAsync(postId, receiverId, User.GetId());
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("read")]
    public async Task<IActionResult> MarkRead(MarkReadDTO dto)
    {
        var userId = User.GetId();
        var result = await messages.MarkReadAsync(dto, userId);
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });

        await hub.Clients.User(result.Value.ToString())
            .SendAsync("MessagesRead", new { postId = dto.PostId, readerId = userId });
        return NoContent();
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var result = await messages.GetConversationsAsync(User.GetId());
        return Ok(result.Value);
    }
}