using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GGPwr.Api.Services; 

[Authorize]

[ApiController]
[Route("api/messages")]
public class MessagesController(MessagesService messages, IHubContext<MessagesHub> hub) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> SendMessage(MessageDTO message)
    {
        var result = await messages.SendMessageAsync(message, User.GetId());
        if (!result.Success) return StatusCode(result.StatusCode, new { message = result.Error });
        await hub.Clients.User(message.ReceiverId.ToString()).SendAsync("ReceiveMessage", result.Value);
        return StatusCode(201, result.Value);
    }

}